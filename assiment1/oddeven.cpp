#include <cstdio>

int main(void )
{
 
    int num;
    printf("Enter the number:");
    scanf("%d",&num);

    if(num%2==0)
    {
        printf("The %d is even Number\n",num);
    }
    else
    {
        printf("The %d is Odd Number\n",num);
    }

}