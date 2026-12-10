function arraySwap(array){
    let arraySwaped = [];

    for(i = 0; i < array.length; i++){
        arraySwaped[i] = array[array.length-1-i];
    }

    return arraySwaped;
}

function minMax(array){
    let minNum;
    let maxNum;

    for(i = 0; i < array.length; i++){
        if(maxNum === undefined){
            maxNum = array[i]
        }
        if(minNum === undefined){
            minNum = array[i]
        }
        if(maxNum < array[i]){
            maxNum = array[i]
        } 
        if(minNum > array[i]){
            minNum = array[i]
        }
    }
    
    if(maxNum === undefined && minNum === undefined){
        return `You didn't enter a single number. Please enter two or more`
    }
    if(minNum === maxNum){
        return 'You entered only one number. Please enter two or more'
    }

    return {Min: minNum, Max: maxNum}
}

function countWords(words){
    wordsPlusCount = {};

    for(i = 0; i < words.length; i++){
        if(wordsPlusCount[words[i]] === undefined){
            wordsPlusCount[words[i]] = 1;
        } else {
            wordsPlusCount[words[i]] += 1;
        }
    }

    if(Object.keys(wordsPlusCount).length === 0){
        return `You didn't enter a single word. Please enter any word`;
    }

    return wordsPlusCount;
}