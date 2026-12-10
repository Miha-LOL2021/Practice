function ComparePrice(product1, product2){
    if(product1.price < product2.price){
        alert(`${product1.name} is cost less than ${product2.name}\nBecause ${product1.name} costs $${centsToDolars(product1.price)} When ${product2.name} costs ${centsToDolars(product2.price)}`)
    } else if(product1.price > product2.price) {
        alert(`${product2.name} is cost less than ${product1.name}\nBecause ${product2.name} costs ${centsToDolars(product2.price)} When ${product1.name} costs ${centsToDolars(product1.price)}`)
    } else {
        alert(`The product cost the same \nBecause ${product2.name} costs ${centsToDolars(product2.price)} and ${product1.name} costs ${centsToDolars(product1.price)}`)
    }
}

function centsToDolars(cents){
    let dolars = (cents / 100).toFixed(2) + '$';
    
    return dolars;
}

const product1 = {
    name: 'T-Shirt',
    price: 2000
};

const product2 = {
    name: 'Pants',
    price: 3500
};