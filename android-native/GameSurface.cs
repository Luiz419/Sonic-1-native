using Android.Content;
using Android.Opengl;
using Android.Views;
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
}

internal sealed class NativeGameRenderer : Java.Lang.Object, GLSurfaceView.IRenderer
{
    private readonly object _gate = new();
    private GameInput _input;
    private int _program;
    private int _position;
    private int _color;
    private long _lastFrameNs;
    private float _sonicX = -0.45f;
    private float _velocityX;

    private const string VertexShader =
        "attribute vec2 aPosition; void main(){ gl_Position=vec4(aPosition,0.0,1.0); }";
    private const string FragmentShader =
        "precision mediump float; uniform vec4 uColor; void main(){ gl_FragColor=uColor; }";

    public void SetInput(GameInput input, bool pressed)
    {
        lock (_gate)
            _input = pressed ? _input | input : _input & ~input;
    }

    public void OnSurfaceCreated(IGL10? gl, Javax.Microedition.Khronos.Egl.EGLConfig? config)
    {
        GLES20.GlClearColor(0.35f, 0.72f, 0.95f, 1f);

        var vertexShader = CompileShader(GLES20.GlVertexShader, VertexShader);
        var fragmentShader = CompileShader(GLES20.GlFragmentShader, FragmentShader);

        _program = GLES20.GlCreateProgram();
        GLES20.GlAttachShader(_program, vertexShader);
        GLES20.GlAttachShader(_program, fragmentShader);
        GLES20.GlLinkProgram(_program);

        _position = GLES20.GlGetAttribLocation(_program, "aPosition");
        _color = GLES20.GlGetUniformLocation(_program, "uColor");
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
        lock (_gate)
            input = _input;

        var direction = ((input & GameInput.Right) != 0 ? 1f : 0f)
                      - ((input & GameInput.Left) != 0 ? 1f : 0f);
        _velocityX = direction * 0.85f;
        _sonicX = Math.Clamp(_sonicX + _velocityX * dt, -0.92f, 0.92f);

        GLES20.GlClear(GLES20.GlColorBufferBit);
        GLES20.GlUseProgram(_program);

        // Temporary native-engine test scene; not original Sonic artwork.
        DrawRect(-1f, -0.72f, 1f, -1f, 0.18f, 0.62f, 0.20f, 1f);
        DrawRect(_sonicX - 0.055f, -0.70f, _sonicX + 0.055f, -0.43f,
            1f, 0.25f, 0.08f, 1f);
    }

    private void DrawRect(
        float left, float top, float right, float bottom,
        float r, float g, float b, float a)
    {
        float[] vertices = [left, top, right, top, left, bottom, right, bottom];

        using var buffer = Java.Nio.ByteBuffer
            .AllocateDirect(vertices.Length * sizeof(float))
            .Order(Java.Nio.ByteOrder.NativeOrder()!)
            .AsFloatBuffer();

        buffer.Put(vertices);
        buffer.Position(0);

        GLES20.GlEnableVertexAttribArray(_position);
        GLES20.GlVertexAttribPointer(_position, 2, GLES20.GlFloat, false, 0, buffer);
        GLES20.GlUniform4f(_color, r, g, b, a);
        GLES20.GlDrawArrays(GLES20.GlTriangleStrip, 0, 4);
        GLES20.GlDisableVertexAttribArray(_position);
    }

    private static int CompileShader(int type, string source)
    {
        var shader = GLES20.GlCreateShader(type);
        GLES20.GlShaderSource(shader, source);
        GLES20.GlCompileShader(shader);
        return shader;
    }
}
