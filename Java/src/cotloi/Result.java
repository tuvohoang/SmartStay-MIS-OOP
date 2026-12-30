package cotloi;

public final class Result<T> {
    private final boolean success;
    private final T value;
    private final String error;

    private Result(boolean success, T value, String error) {
        this.success = success;
        this.value = value;
        this.error = error == null ? "" : error;
    }

    public static <T> Result<T> ok(T value) { return new Result<>(true, value, ""); }

    public static <T> Result<T> fail(String error) {
        if (error == null || error.isBlank()) throw new IllegalArgumentException("Thông báo lỗi không được rỗng.");
        return new Result<>(false, null, error);
    }

    public boolean isSuccess() { return success; }
    public T getValue() { return value; }
    public String getError() { return error; }

    @Override
    public String toString() {
        return success ? "[OK] " + value : "[LỖI NGHIỆP VỤ] " + error;
    }
}
