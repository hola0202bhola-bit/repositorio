// core/Articulo.js
class Articulo {
    constructor(nombre, sku, color, marca, precio, stock) {
        this.nombre = nombre;
        this.sku = sku;
        this.color = color;
        this.marca = marca;
        this.precio = precio;
        this.stock = stock;
    }

    toString() {
        return `Artículo: ${this.nombre} (SKU: ${this.sku}, Color: ${this.color}, Marca: ${this.marca}, Precio: $${this.precio}, Stock: ${this.stock})`;
    }
}

module.exports = Articulo;