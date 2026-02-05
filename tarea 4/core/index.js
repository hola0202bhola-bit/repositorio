// core/index.js
const Articulo = require('./Articulo');
const ArticuloRepository = require('./ArticuloRepository');

function run() {
    console.log('Hello from core!');
}

module.exports = {
    run,
    Articulo,
    ArticuloRepository
};