#include<iostream>
#include<cstdio>
#include<string>
#include<vector>

using namespace std;


class Date{

public:
  Date(int d = 1, string m = "January", int y = 2025 ){
    date = d;
    month = m;
    year = y;
  }


  void PrintDate(){
    cout << date << " " << month << " " << year << endl;
  }


bool operator<(const Date& rhs) const {
    if (year != rhs.year)
        return year < rhs.year;

    return date < rhs.date;
}


void setDate(int d){
 
  date = d;
}
int getDate(){
    return date;
}

void setMonth(string m){

    month = m;
   }
string getMonth(){
       return month;
   }


void setYear(int y){
    year = y;
}

int setYear(){
       return year;
}
   

private:
  int date;
  string month;
  int year;
};


// bool checkdate(int dates, string months){
//     vector<string>m;
//     m.push_back("January");
//     m.push_back("February");
//     m.push_back("March");
//     m.push_back("April");
//     m.push_back("May");
//     m.push_back("June");
//     m.push_back("July");
//     m.push_back("August");
//     m.push_back("September");
//     m.push_back("October");
//     m.push_back("November");
//     m.push_back("December");

   
//     if(dates > 32 ) return false;
//     for(int i =0;i<m.size();i++){
//       if(!months.compare(m[i])){
//         return false;
//       }
//     }
//     return true;
// }


void inputDate(Date* each ){
   
    int dates, years;
    string months;
    cout << "Enter the date " << endl;
    cin >> dates;
    cout << "Enter the month " << endl;
    cin >> months;
    cout << "Enter the years " << endl;
    cin >> years;

    
       each->setDate(dates);
       each->setMonth(months);
       each->setYear(years);
    
    
}
int main(void){
 
Date d1;
inputDate(&d1);
d1.PrintDate();


Date d2;
inputDate(&d2);
d2.PrintDate();

Date d3 = (d1 < d2) ? d2:d1;

cout << "The bigger date is  : " << endl;

d3.PrintDate();

    
}



