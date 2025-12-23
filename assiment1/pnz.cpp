#include <cstdio>

int main(void)
{
    int num;
printf("Enter the number:");
scanf("%d",&num);

if(num>0)
{
    printf("The number is the positive!!\n");
}
else if(num<0)
{
    printf("The number is negative!!\n");
}
else
{
    printf("The number is zero\n");
}

}