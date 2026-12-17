import * as moment from "moment"

function setLastUpdatedTime() {
  const formattedTime = moment().format("MM/DD/YYYY HH:mm");

  document.getElementById("LastUpdatedSpan").innerHTML = `Last Updated: ${formattedTime}`;
}
