#include <cstdio>




int main(void )
{

    int year;
    printf("Enter the year:");
    scanf("%d",&year);
if(year%4==0 && year%100==0 || year%400==0)
{
    printf("The year is leaf year!!\n");
}
else
{
    printf("The year is normal year!!\n");
}


}