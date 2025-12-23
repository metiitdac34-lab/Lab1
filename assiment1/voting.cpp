#include <cstdio>

int main(void)
{

    int age;

    printf("Enter your age:");
    scanf("%d",&age);

    if(age>=18)
    {
        printf("Your eligible for voting!!\n");
    }
    else
    {
        printf(" Unfortunatly your not eligible for voting!!\n");
    }
}