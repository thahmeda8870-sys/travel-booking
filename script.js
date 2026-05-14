/* =========================================================
FILE : script.js
========================================================= */

/* ================= PAGE NAVIGATION ================= */

function goToBooking(){

  window.location.href = "booking.html";

}

function backHome(){

  window.location.href = "index.html";

}

/* ================= BOOKING FORM ================= */

const bookingForm =
document.getElementById("bookingForm");

if(bookingForm){

  bookingForm.addEventListener(
    "submit",
    function(event){

      event.preventDefault();

      const name =
      document.getElementById("name").value;

      const destination =
      document.getElementById("destination").value;

      const people =
      document.getElementById("people").value;

      localStorage.setItem(
        "travelerName",
        name
      );

      localStorage.setItem(
        "destination",
        destination
      );

      localStorage.setItem(
        "travelers",
        people
      );

      window.location.href =
      "thankyou.html";

    }
  );

}

/* ================= THANK YOU PAGE ================= */

const thankText =
document.getElementById("thankText");

if(thankText){

  const userName =
  localStorage.getItem("travelerName");

  const destination =
  localStorage.getItem("destination");

  const travelers =
  localStorage.getItem("travelers");

  thankText.innerHTML =
  `
  Thank you <b>${userName}</b> for booking your trip to
  <b>${destination}</b> for
  <b>${travelers}</b> traveler(s).<br><br>
  Your travel reservation has been confirmed successfully ✈
  `;

}