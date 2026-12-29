package vn.ute.smartstay.repository;

import java.util.List;
import vn.ute.smartstay.domain.Entity;

public interface IRepository<T extends Entity<TId>, TId> {
    void add(T entity);
    T getById(TId id);
    List<T> getAll();
}
