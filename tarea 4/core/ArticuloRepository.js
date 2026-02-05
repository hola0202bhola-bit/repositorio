// core/ArticuloRepository.js
const Articulo = require('./Articulo');

class ArticuloRepository {
    constructor() {
        this.articulos = [
            new Articulo('Camisa Polo', 'CP-001', 'Azul', 'Marca Cool', 29.99, 150),
            new Articulo('Pantalón Jean', 'PJ-002', 'Negro', 'Marca Denim', 49.99, 5),
            new Articulo('Zapatillas Deportivas', 'ZD-003', 'Blanco', 'Marca Runner', 89.99, 8),
            new Articulo('Gorra', 'GO-004', 'Rojo', 'Marca Cap', 15.00, 200),
        ];
    }

    getAll() {
        return this.articulos;
    }

    getLowStock(limit = 10) {
        return this.articulos.filter(articulo => articulo.stock < limit);
    }

    add(articulo) {
        if (!(articulo instanceof Articulo)) {
            throw new Error('Solo se pueden agregar instancias de la clase Articulo.');
        }
        this.articulos.push(articulo);
        return articulo;
    }
}

module.exports = ArticuloRepository;