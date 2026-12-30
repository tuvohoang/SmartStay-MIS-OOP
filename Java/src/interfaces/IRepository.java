package interfaces;

import model.Entity;

import java.util.List;

public interface IRepository<T extends Entity<TId>, TId> {
    void add(T entity);
    T getById(TId id);
    List<T> getAll();
}
