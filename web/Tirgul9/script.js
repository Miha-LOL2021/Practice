function writeInput(key){
    if(key.length == 1){
        document.querySelector('.p1').innerHTML += key;
    }
    if(key == 'Backspace'){
        let userInput = document.querySelector('.p1').innerHTML;
        document.querySelector('.p1').innerHTML = userInput.slice(0, -1);
    }
}

function calculatePrice(){
    const inputElement = document.querySelector('.input2');
    let userInput = Number(inputElement.value);

    userInput *= 100

    if (isNaN(userInput)) {
        document.querySelector('.p2').innerHTML = 'Please enter a number';
        return;
    }

    if (userInput === 0){
        document.querySelector('.p2').innerHTML = '';
        return;
    }

    if(userInput < 4000){
        userInput = userInput + 1000;
    }

    let finalResult = '$' + (userInput / 100).toFixed(2) ;
    document.querySelector('.p2').innerHTML = finalResult;
}

function isEnterPress(key){
    if(key === 'Enter'){
       calculatePrice() 
    }
}

function isNotNumber(key){
    if(key === 'Enter' || key === 'Backspace'){
       return; 
    }

    if(isNaN(Number(key))){
        document.querySelector('.p2').innerHTML = 'Please enter a number';
    }
}

function isInput(key){
    if(key === 'Backspace'){
        if(document.querySelector('.input2').value === ''){
        document.querySelector('.p2').innerHTML = '';
        }
    }
}

function clicked(id){
    id.style.backgroundColor = 'white';
    id.style.color = 'lightslategray';

    if(id !== lastClick){
        if(lastClick !== undefined){
            lastClick.style.backgroundColor = 'lightslategray';
            lastClick.style.color = 'white';  
        }   
    }
    
    lastClick = id;
}

let lastClick;