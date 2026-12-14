using Android.Content;
using Android.Opengl;
using Android.Views;
using Android.Graphics;
using Javax.Microedition.Khronos.Opengles;

namespace Sonic1Native;

[Flags]
public enum GameInput { None = 0, Left = 1, Right = 2, Jump = 4 }

public sealed class GameSurface : GLSurfaceView
{
    private readonly NativeGameRenderer _renderer;

    public GameSurface(Context context) : base(context)
    {
        SetEGLContextClientVersion(2);
        _renderer = new NativeGameRenderer();
        SetRenderer(_renderer);
        RenderMode = Rendermode.Continuously;
        PreserveEGLContextOnPause = true;
    }

    public void SetInput(GameInput input, bool pressed) => _renderer.SetInput(input, pressed);
    public void SetSonicAssets(byte[] art, byte[] palette) => _renderer.SetSonicAssets(art, palette);
}

internal sealed class NativeGameRenderer : Java.Lang.Object, GLSurfaceView.IRenderer
{
    private readonly object _gate = new();
    private GameInput _input;
    private byte[]? _pendingArt;
    private byte[]? _pendingPalette;
    private int _program;
    private int _position;
    private int _texCoord;
    private int _textureUniform;\n    private int _colorUniform;\n    private int _texturedUniform;
    private int _sonicTexture;
    private long _lastFrameNs;
    private float _sonicX = -0.45f;
    private float _sonicY = -0.51f;
    private float _velocityY;
    private bool _wasJumpPressed;

    private const string VertexShader =
        "attribute vec2 aPosition; attribute vec2 aTexCoord; varying vec2 vTexCoord;" +
        "void main(){ gl_Position=vec4(aPosition,0.0,1.0); vTexCoord=aTexCoord; }";
    private const string FragmentShader =
        "precision mediump float; uniform sampler2D uTexture; varying vec2 vTexCoord;" +
        "void main(){ gl_FragColor=texture2D(uTexture,vTexCoord); }";

    public void SetInput(GameInput input, bool pressed)
    {
        lock (_gate)
            _input = pressed ? _input | input : _input & ~input;
    }

    public void SetSonicAssets(byte[] art, byte[] palette)
    {
        lock (_gate)
        {
            _pendingArt = art;
            _pendingPalette = palette;
        }
    }

    public void OnSurfaceCreated(IGL10? gl, Javax.Microedition.Khronos.Egl.EGLConfig? config)
    {
        GLES20.GlClearColor(0.36f, 0.68f, 0.94f, 1f);

        var vertexShader = CompileShader(GLES20.GlVertexShader, VertexShader);
        var fragmentShader = CompileShader(GLES20.GlFragmentShader, FragmentShader);

        _program = GLES20.GlCreateProgram();
        GLES20.GlAttachShader(_program, vertexShader);
        GLES20.GlAttachShader(_program, fragmentShader);
        GLES20.GlLinkProgram(_program);

        _position = GLES20.GlGetAttribLocation(_program, "aPosition");
        _texCoord = GLES20.GlGetAttribLocation(_program, "aTexCoord");
        _textureUniform = GLES20.GlGetUniformLocation(_program, "uTexture");\n        _colorUniform = GLES20.GlGetUniformLocation(_program, "uColor");\n        _texturedUniform = GLES20.GlGetUniformLocation(_program, "uTextured");
        _lastFrameNs = Java.Lang.JavaSystem.NanoTime();
    }

    public void OnSurfaceChanged(IGL10? gl, int width, int height) =>
        GLES20.GlViewport(0, 0, width, height);

    public void OnDrawFrame(IGL10? gl)
    {
        var now = Java.Lang.JavaSystem.NanoTime();
        var dt = Math.Clamp((now - _lastFrameNs) / 1_000_000_000f, 0f, 0.05f);
        _lastFrameNs = now;

        GameInput input;
        byte[]? art;
        byte[]? palette;
        lock (_gate)
        {
            input = _input;
            art = _pendingArt;
            palette = _pendingPalette;
            _pendingArt = null;
            _pendingPalette = null;
        }

        if (art is not null && palette is not null)
            UploadSonicTexture(art, palette);

        var direction = ((input & GameInput.Right) != 0 ? 1f : 0f)
                      - ((input & GameInput.Left) != 0 ? 1f : 0f);
        _sonicX = Math.Clamp(_sonicX + direction * 0.85f * dt, -0.88f, 0.88f);

        var jumpPressed = (input & GameInput.Jump) != 0;
        if (jumpPressed && !_wasJumpPressed && _sonicY <= -0.509f)
            _velocityY = 1.55f;
        _wasJumpPressed = jumpPressed;

        _velocityY -= 3.8f * dt;
        _sonicY += _velocityY * dt;
        if (_sonicY < -0.58f)
        {
            _sonicY = -0.58f;
            _velocityY = 0f;
        }

        GLES20.GlClear(GLES20.GlColorBufferBit);
        GLES20.GlUseProgram(_program);

        // Green Hill-inspired placeholder ground remains until the real level
        // tile/chunk pipeline is implemented in the next milestone.
        DrawGround();
        if (_sonicTexture != 0)
            DrawSonic();
        else
            DrawImportHint();
    }

    private void DrawGround()
    {
        GLES20.GlDisable(GLES20.GlBlend);
        var vertices = new float[] { -1f, -0.72f, 1f, -0.72f, -1f, -1f, 1f, -1f };
        DrawSolid(vertices, 0.22f, 0.62f, 0.24f, 1f);
    }

    private void DrawImportHint()
    {
        // No fake player placeholder: the app waits for the authentic source art.
        var vertices = new float[] { -0.025f, -0.08f, 0.025f, -0.08f, -0.025f, -0.12f, 0.025f, -0.12f };
        DrawSolid(vertices, 1f, 1f, 1f, 0f);
    }

    private void DrawSolid(float[] vertices, float r, float g, float b, float a)
    {
        using var buffer = Java.Nio.ByteBuffer
            .AllocateDirect(vertices.Length * sizeof(float))
            .Order(Java.Nio.ByteOrder.NativeOrder()!)
            .AsFloatBuffer();
        buffer.Put(vertices);
        buffer.Position(0);

        GLES20.GlEnableVertexAttribArray(_position);
        GLES20.GlVertexAttribPointer(_position, 2, GLES20.GlFloat, false, 0, buffer);
        GLES20.GlDisableVertexAttribArray(_texCoord);
        GLES20.GlUniform1f(_texturedUniform, 0f);\n        GLES20.GlUniform4f(_colorUniform, r, g, b, a);
        GLES20.GlDrawArrays(GLES20.GlTriangleStrip, 0, 4);
    }

    private void UploadSonicTexture(byte[] art, byte[] palette)
    {
        using var bitmap = SonicSprite.BuildStandingFrame(art, palette);
        if (_sonicTexture == 0)
        {
            var textures = new int[1];
            GLES20.GlGenTextures(1, textures, 0);
            _sonicTexture = textures[0];
        }

        GLES20.GlBindTexture(GLES20.GlTexture2d, _sonicTexture);
        GLES20.GlTexParameteri(GLES20.GlTexture2d, GLES20.GlTextureMinFilter, GLES20.GlNearest);
        GLES20.GlTexParameteri(GLES20.GlTexture2d, GLES20.GlTextureMagFilter, GLES20.GlNearest);
        GLES20.GlTexParameteri(GLES20.GlTexture2d, GLES20.GlTextureWrapS, GLES20.GlClampToEdge);
        GLES20.GlTexParameteri(GLES20.GlTexture2d, GLES20.GlTextureWrapT, GLES20.GlClampToEdge);
        GLUtils.TexImage2D(GLES20.GlTexture2d, 0, bitmap, 0);
        GLES20.GlBindTexture(GLES20.GlTexture2d, 0);
    }

    private void DrawSonic()
    {
        var vertices = new float[]
        {
            _sonicX - 0.105f, _sonicY + 0.21f,
            _sonicX + 0.105f, _sonicY + 0.21f,
            _sonicX - 0.105f, _sonicY - 0.21f,
            _sonicX + 0.105f, _sonicY - 0.21f
        };
        var texCoords = new float[] { 0f, 1f, 1f, 1f, 0f, 0f, 1f, 0f };

        using var vertexBuffer = Java.Nio.ByteBuffer
            .AllocateDirect(vertices.Length * sizeof(float))
            .Order(Java.Nio.ByteOrder.NativeOrder()!)
            .AsFloatBuffer();
        vertexBuffer.Put(vertices);
        vertexBuffer.Position(0);

        using var uvBuffer = Java.Nio.ByteBuffer
            .AllocateDirect(texCoords.Length * sizeof(float))
            .Order(Java.Nio.ByteOrder.NativeOrder()!)
            .AsFloatBuffer();
        uvBuffer.Put(texCoords);
        uvBuffer.Position(0);

        GLES20.GlEnable(GLES20.GlBlend);
        GLES20.GlBlendFunc(GLES20.GlSrcAlpha, GLES20.GlOneMinusSrcAlpha);
        GLES20.GlActiveTexture(GLES20.GlTexture0);
        GLES20.GlBindTexture(GLES20.GlTexture2d, _sonicTexture);
        GLES20.GlUniform1i(_textureUniform, 0);\n        GLES20.GlUniform1f(_texturedUniform, 1f);

        GLES20.GlEnableVertexAttribArray(_position);
        GLES20.GlVertexAttribPointer(_position, 2, GLES20.GlFloat, false, 0, vertexBuffer);
        GLES20.GlEnableVertexAttribArray(_texCoord);
        GLES20.GlVertexAttribPointer(_texCoord, 2, GLES20.GlFloat, false, 0, uvBuffer);
        GLES20.GlDrawArrays(GLES20.GlTriangleStrip, 0, 4);
        GLES20.GlDisableVertexAttribArray(_position);
        GLES20.GlDisableVertexAttribArray(_texCoord);

        GLES20.GlBindTexture(GLES20.GlTexture2d, 0);
        GLES20.GlDisable(GLES20.GlBlend);
    }

    private static int CompileShader(int type, string source)
    {
        var shader = GLES20.GlCreateShader(type);
        GLES20.GlShaderSource(shader, source);
        GLES20.GlCompileShader(shader);
        return shader;
    }
}
