package vn.ute.smartstay.common;

public final class Result<T> {
    private final boolean success;
    private final T value;
    private final String error;

    private Result(boolean success, T value, String error) {
        this.success = success;
        this.value = value;
        this.error = error;
    }

    public static <T> Result<T> ok(T value) {
        return new Result<>(true, value, null);
    }

    public static <T> Result<T> fail(String error) {
        String msg = (error == null || error.trim().isEmpty()) ? "Lỗi nghiệp vụ không xác định." : error;
        return new Result<>(false, null, msg);
    }

    public boolean isSuccess() { return success; }
    public T getValue() { return value; }
    public String getError() { return error; }

    @Override
    public String toString() {
        return success ? "[OK] " + value : "[FAIL] " + error;
    }
}
