Feature: EAEAppTest

@smoke
Scenario: Test login operation of EA Application
  Given I navigate to application
  And I click login link
  And I enter following login details
    | username | password |
    | admin    | password |
  Then I see Employee Lists
  