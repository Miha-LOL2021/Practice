let score = JSON.parse(localStorage.getItem('score')) || {
    wins: 0,
    losses: 0,
    ties: 0
}

localStorage.getItem('score', JSON.stringify(score));

function getComputerMove(){
    const randomNum = Math.random(0, 1)
    let computerMove;

  if(randomNum <= 1/3){
    computerMove = 'Rock'
  }
  if(randomNum > 1/3 && randomNum <= 2/3){
    computerMove = 'Paper'
  }
  if(randomNum > 2/3){
    computerMove = 'Scissors'
  }

  return computerMove;
}

function game(playerMove){
    const computerMove = getComputerMove();

    if(playerMove === "Rock"){
        if(computerMove === "Rock"){
            score.ties++; 
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nTie (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }   
        if(computerMove === "Paper"){
            score.losses++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nLose (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }   
        if(computerMove === "Scissors"){
            score.wins++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nWin! (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }  
    }

    if(playerMove === "Paper"){
        if(computerMove === "Rock"){
            score.wins++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nWin! (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }   
        if(computerMove === "Paper"){
            score.ties++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nTie (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }   
        if(computerMove === "Scissors"){
            score.losses++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nLose (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }  
    }

    if(playerMove === "Scissors"){
        if(computerMove === "Rock"){
            score.losses++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nlose (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }   
        if(computerMove === "Paper"){
            score.wins++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nWin! (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }   
        if(computerMove === "Scissors"){
            score.ties++;
            document.querySelector('p').innerHTML = `Your move is: ${playerMove}. Computer response is: ${computerMove}\nTie (Wins: ${score.wins}. Losses: ${score.losses}. Ties: ${score.ties})`;
        }  
    }

    localStorage.setItem('score', JSON.stringify(score));
}

function resetScore(){
    score.wins = 0;
    score.losses = 0;
    score.ties = 0;
    localStorage.removeItem('score')
    document.querySelector('p').innerHTML = ''
}