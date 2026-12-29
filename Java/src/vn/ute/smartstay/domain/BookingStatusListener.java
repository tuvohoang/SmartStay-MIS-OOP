package vn.ute.smartstay.domain;

@FunctionalInterface
public interface BookingStatusListener {
    void onStatusChanged(String maDP, String trangThaiCu, String trangThaiMoi, String ghiChu);
}
