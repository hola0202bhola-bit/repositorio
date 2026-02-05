// application/main.js
const { Articulo, ArticuloRepository } = require('../core');

console.log('--- DEMOSTRACIÓN DE CASOS DE USO DE ARTÍCULOS ---');

const repository = new ArticuloRepository();

// 1. Consultar todos los artículos
console.log('\n1. TODOS LOS ARTÍCULOS:');
const allArticles = repository.getAll();
allArticles.forEach(articulo => console.log(articulo.toString()));

// 2. Consultar artículos con existencia menor a 10
console.log('\n2. ARTÍCULOS CON BAJO STOCK (< 10):');
const lowStockArticles = repository.getLowStock(10);
lowStockArticles.forEach(articulo => console.log(articulo.toString()));

// 3. Agregar un nuevo artículo
console.log('\n3. AGREGANDO NUEVO ARTÍCULO:');
const nuevoArticulo = new Articulo('Calcetines', 'CA-005', 'Gris', 'Marca Comfort', 9.99, 50);
repository.add(nuevoArticulo);
console.log('Se agregó el siguiente artículo:', nuevoArticulo.toString());

// Verificar que el artículo fue agregado
console.log('\nLISTA ACTUALIZADA DE TODOS LOS ARTÍCULOS:');
const updatedArticles = repository.getAll();
updatedArticles.forEach(articulo => console.log(articulo.toString()));