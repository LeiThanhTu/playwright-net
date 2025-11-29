Feature: EAEAppTest1

@smoke
Scenario: Test login operation of EA Application1
  Given I navigate to application
  And I click login link
  And I enter following login details
    | username | password |
    | admin    | password |
  Then I see Employee Lists
  