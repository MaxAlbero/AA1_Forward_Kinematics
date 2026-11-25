public struct Complex
{
    public float real;
    public float imag;
    public Complex(float real, float imaginary)
    {
        this.real = real;
        imag = imaginary;
    }
    public static Complex Multiply(Complex a, Complex b)
    {
        return new Complex(a.real * b.real - a.imag * b.imag,
                           a.real * b.imag + a.imag * b.real);
    }
    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(a.real + b.real, a.imag + b.imag);
    }
    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(a.real - b.real, a.imag - b.imag);
    }
    public static Complex operator /(Complex a, Complex b)
    {
        float denominator = b.real * b.real + b.imag * b.imag;
        return new Complex((a.real * b.real + a.imag * b.imag) / denominator,
                           (a.imag * b.real - a.real * b.imag) / denominator);
    }
}