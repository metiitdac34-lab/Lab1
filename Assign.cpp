#include<cstdio>
#include<iostream>
#include<string>
using namespace std;
class Student{
public: 

void setName(string n){
    name = n;
}
void setAdd(int a){
    id = a;
}
void setMarks(int m){
    marks = m;
}

string getName(){
    return name;
}
int getAdd(){
    return id;
}
int getMarks(){
    return marks;
}

void Print(){
    printf("%s %d %d" , name, id, marks);

}

private:
  string name;
  int id;
  int marks;
};

void HighestMarks(Student s , int* highest , int* id,int n){
    for(int i=0 ;i<n;i++){
        if(highest < s.getMarks()){
            highest = s.getMarks();
            id = i;
        }
    }
}

int main(void){
   int  n;
   printf("Enter no of student\n");
   scanf("%d", &n);

   Student s[n];

   for(int i =0;i<n;i++){
    scanf("%d", )
    s[i] = 
   }
   printf("The student details whose marks are highest\n");
   int highest  = 0; int id = 0;
   for(int i =0;i<n;i++){
    HighestMarks(s[i], &highest, &id, n); 
   }

   s[id].Print();

}