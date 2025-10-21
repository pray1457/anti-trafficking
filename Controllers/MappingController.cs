using HotspotAndTips.Helpers;
using HotspotAndTips.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;



namespace HotspotAndTips.Controllers
{
    public class MappingController : Controller
    {
          private static List<State> State = new List<State>
        {
          
        };//end of states 

            public static List<TraffickingStat> Stats = new List<TraffickingStat> {
          new TraffickingStat {
            StatId = 1,
            StateId=1,
            KnownCases = 114, // does not include victim count 
            Reported = 300,
            Tips = "Trafficking cases in Tennessee is moderate and the rate of cases per populations is high. Tennessee do to its geography is a popular route human traffickers often take" +
              "while transporting victims. While the mountains may seem like a barrier, remote or rural areas in Tennessee are often used by traffickers to hide victims" +
              "With connections to Interstate 40, Interstate 75, and Interstate 24. These highways provide traffickers with easy access to other states and urban centers, making it a central hub for trafficking operations"
          },//end of TN,
            new TraffickingStat
            {
                StatId = 2,
                StateId=2,
                KnownCases= 1043,
                Reported= 3152,
                Tips = "Trafficking cases in Califonria is the highest in the country and rate of cases per population is also very high. In California cities like Los Angeles, San Diego, and San Francisco are hotspots for human trafficking due to their large populations and status as major tourist destinations.California shares a long border with Mexico, facilitating the movement of individuals across countries. " +
                "Traffickers often exploit this proximity to smuggle victims into the United States, where they may be forced into labor or sex trafficking."
            },//end of CALI
           
            new TraffickingStat
            {
                StatId=3,
                StateId=3,
                KnownCases = 57,
                Reported= 203,
                Tips ="Alabama has many interstates such as I-20, I-10, I-65, connecting major cities and neighboring states. The most notable is I-20 known as a \"Super Highway\", this is a signifigant route for human trafficking." +
                " Alabama has alot of urban areas, urban areas often have a higher demand for illicit services. Labor explotation in Alabama is high in rural areas"
            }, //end of Alabama
            new TraffickingStat
            {
                StatId=4,
                StateId=4,
                KnownCases = 9,
                Reported = 51,
                Tips ="While Alaska dosen't have as many reported cases Alaska does have many links to human trafficking. Alaska's vast and remote landscapes, combined with limited transportation infrastructure, can make certain communities more vulnerable. " +
                " Major cities like Anchorage and Fairbanks serve as transportation hubs for human trafficking. Alaska has a rising risk of minor abuse, traffickers are looking for vulnerabilities" +
                " Studies indicate that within 48 hours of becoming homeless, one in three children in Alaska may be approached by a trafficker"
            },
            new TraffickingStat
            {
                StatId=5,
                StateId=5,
                KnownCases =180, //318 victims
                Reported=469,
                Tips ="Arizona's proximity to the U.S.-Mexico border and its extensive highway system make it a prime transit and destination area for both sex and labor trafficking." +
                " Major cities like Phoenix serve as hubs for trafficking activities, with online advertisements being a common venue for sex trafficking." +
                " Arizona's conferences and professional sporting events and close proximity to other tourist destinations, including Las Vegas and San Diego, also draw in traffickers"

            },//arizona

            new TraffickingStat
            {
                StatId=6,
                StateId =6,
                KnownCases =74, //175 victims
                Reported =157,
                Tips="Arkansas's central location in the U.S., intersected by major highways like I-40 and I-30, facilitates the movement of traffickers and victims. " +
                " These routes are often used for transporting individuals across state lines, making it challenging for law enforcement to monitor and intercept trafficking activities" +
                " Limited job opportunities in certain areas of Arkansas can lead individuals to accept risky employment offers, which may turn out to be exploitative. Industries such as agriculture, construction," +
                " and domestic work have been identified as sectors where labor trafficking can occur. Arkansas has identified multiple \"Massage Buisnesses\" that exploited women from vulnerable backgrounds"
            },//Arkansas
            new TraffickingStat
            {
                StatId =7,
                StateId=7,
                KnownCases= 165, //298 victims
                Reported =440,
                Tips="Colorado's central location in the U.S. and its extensive highway system make it a transit point for traffickers. Major interstates like I-70 and I-25 facilitate the movement of victims across state lines" +
                " Colorado had the 10th highest reporting rate in 2023, here are the counties with most reported locations and trfficking activity, Adams County: 26% of cases, Denver County: 18% of cases, Boulder County: 15% of cases"
            },//colorodo

            new TraffickingStat
            {
                StatId=8,
                StateId=8,
                KnownCases= 42,//63 victims 
                Reported=219,
                Tips ="Conneticut isnt particularly high in trafficking activity. Some things to keep aware of interstate 95 makes it a strategic route for traffickers, facilitating the movement of victims between major cities. FairField County, Bridgeport: This city has been highlighted as a significant area for human trafficking activities. Factors contributing to this include its location along major transportation routes and a high number of unaccompanied migrant children placed with sponsors in the area, which can increase vulnerability to trafficking." +
                " Bradley International Airport has been identified as a critical point for trafficking activities, and moving victims across states"


            },//conneticut

            new TraffickingStat
            {
                StatId=9,
                StateId=9,
                KnownCases=31, //46
                Reported=90,
                Tips="Trafficking cases is low in Conneticut, and cases rate per population is also low. Things to be aware of, New castle country its Urban Centers: Cities like Wilmington and Newark, due to their population density and proximity to major highways, have been identified as areas with increased trafficking activity. The presence of transportation hubs facilitates the movement of traffickers and victims." +
                " Sussex country its Agricultural Regions: The county's agricultural industry, which employs a significant number of migrant workers, has been linked to labor trafficking cases"
            },//delaware
            new TraffickingStat
            {
                StatId=10,
                StateId=10,
                KnownCases= 680,//1172
                Reported =1904,
                Tips="Florida is very high in Trafficking cases  and rate of cases per population is also very high. Please be aware of the following information, Florida's extensive tourism industry and transportation infrastructure, including major highways, airports, and seaports, facilitate the movement and exploitation of victims. Miami has the highest reported cases of trafficking in 2023 in the State.The city's international airport and seaport make it a significant transit point for traffickers. Broward County, Orlando, Sarasota all indicate a high prevalence in the area" +
                " Sarasota has been labeled a hotspot for trafficking by local leaders and due to tourist Orlando has become vulnerable to trafficking activities. Immokalee Known for its agricultural industry, the area has faced issues related to labor trafficking, particularly among migrant workers "

            },//Florida
            new TraffickingStat
            {
                StatId=11,
                StateId =11,
                KnownCases=263, //499
                Reported = 653,
                Tips =" Trafficking cases in Georgia is high and the rate of cases per population is also high, some things to be aware of Atlanta's status as a major transportation center, featuring Hartsfield-Jackson Atlanta International Airport and an extensive highway network, facilitates the movement of traffickers and victims. This infrastructure makes it easier for traffickers to operate and transport individuals across regions. Urban Hotspots: Atlanta, being a major metropolitan area, has been identified as a significant center for sex trafficking activities" +
                " Transportation Hubs: Georgia's extensive transportation network, including major highways and the Hartsfield-Jackson Atlanta International Airport, facilitates the movement of traffickers and victims." +
                " Their are alot of gangs in Georgia playing a big roles in human trafficking and mainly child trafficking in Georgia."
            },//Georgia

            new TraffickingStat
            {
                StatId =12,
                StateId=12,
                KnownCases =29,//49
                Reported = 110,
                Tips="Trafficking cases in Hawaii is lower and the rate of cases is low, things to be aware of Hawaii faces challenges in addressing human trafficking due to its geographic isolation, tourism-driven economy, and diverse population. These factors can create environments where trafficking can occur, often undetected." +
                " Hawaii's location in the Pacific Ocean can make it difficult for victims to escape or seek help, especially when traffickers exploit the state's remoteness. Oʻahu (including Honolulu) has reported the highest number of trafficking cases. A study found that 45.4% of identified sex trafficking victims resided on Oʻahu" +
                " Maui and Hawaiʻi Island (Big Island) are also hotspots where the most cases have been reported in Hawaii. Maui has areas with known fronts for prostitution, such as certain massage parlors and hostess bars."

            },//hawaii

            new TraffickingStat
            {
                StatId=13,
                StateId= 13,
                KnownCases =28, //55 victims
                Reported=92,
                Tips="Trafficking cases in Idaho is lower and the rate of cases per population is low, things to be aware of in Idaho certain regions and populations more vulnerable due to various socio-economic and geographic factors." +
                " Twin Falls county is identified as a significant hotspot, Twin Falls County reported nearly 50 suspected human trafficking cases second in state." +
                " Southern Idaho, this region, including areas like Twin Falls and the I-84 corridor near the Oregon border, has seen increased trafficking activity." +
                " I-84 Corridor, this stretch of Interstate 84, particularly near Ontario on the Oregon-Idaho border, has become a known route for traffickers, with rest stops and nearby towns being areas of concern."

            },//Idaho
            new TraffickingStat
            {
                StateId=14,
                StatId=14,
                KnownCases=269, //427 vicims
                Reported = 760,
                Tips = "Trafficking in Illinois is high and cases per population is moderate, things to be aware of, Illinois's central location in the U.S., coupled with its extensive transportation infrastructure, facilitates the movement of traffickers and victims." +
                " Chicago is a major transportation hub with extensive airports and highways. Chicago accounts for over 55% of the state's reported human trafficking cases." +
                " Interstates like I-55, I-57, and I-90, facilitates the movement of traffickers and victims." +
                 " Gangs in Illinois, particularly in urban areas, are increasingly involved in human trafficking, using it as a source of revenue."
            },//Illinois  
            new TraffickingStat
            {
                StateId=15,
                StatId=15,
                KnownCases=110, //185 victims
                Reported= 286,
                Tips="Trafficking in Indiana is moderate and the rate of cases per population is moderate. Things to be aware of, Indianapolis Metropolitan Area is a major urban center, Indianapolis has a high incidence of both labor and sex trafficking." +
                " Areas along interstates like I-65, I-70, and I-74 are known routes for traffickers, with rest stops and nearby towns being areas of concern.Lake County, Indiana: Situated in the northwestern corner of Indiana, also bordering Lake Michigan and adjacent to Chicago's southern suburbs making it a hotspot for trafficking as well"
            },//indiana
            new TraffickingStat
            {
                StatId=16,
                StateId=16,
                KnownCases=72, //victims 178
                Reported=200,
                Tips="Trafficking cases in Iowa is moderate and the rate of cases per population is high, things to be aware of Iowa's central location and the intersection of major interstates like I-35 and I-80 facilitate the movement of traffickers and victims across state lines. Urban centers Cities like Des Moines and Cedar Rapids have reported cases of trafficking, particularly in the hospitality industry"
            },//Iowa
            new TraffickingStat
            {
                StateId=17,
                StatId=17,
                KnownCases= 59, ///79 victims
                Reported = 208,
                Tips ="Trafficking cases in Kansas are low and the rate of cases per population is high. Things to be aware of in Kansas, the central location and extensive transportation networks contribute to its vulnerability, making it a transit and destination point for traffickers.I-70 and I-35 intersect in Kansas, facilitating the movement of traffickers and victims. " +
                " Cities like Wichita and Kansas City are recognized as significant hubs for trafficking activities. Overland Park and Johnson County, these areas have seen increased trafficking activities, particularly in hotels and motels. The Overland Park Police Department has noted that traffickers often exploit the city's extensive hotel infrastructure and transportation access. Be aware of Wallace county, highway 40 has been a hotspot for trafficking activities."
            },//Kansas
            new TraffickingStat
            {
                StateId=18,
                StatId=18,
                KnownCases=77, //178
                Reported =328,
                Tips="Trafficking cases in Kentucky is lower and rate of cases per population is moderate. Kentucky's extensive highway system and rural landscapes facilitate the movement and concealment of trafficking activities. Trafficking has been reported in all 120 counties, occurring in both urban centers and small towns." +
                " A noteable characteristic in Kentucky is the prevalence of familial trafficking, where victims explict family members, for drugs or money. 60 percent in the state are child trafficking involving family members as perpetrators. Jeferson County(Louisville), an urban center with reported sex trafficking cases." +
                " Lexington, Reports of labor trafficking, including domestic serivitude. Green,Taylor, Adair, and Barren Counties, involve ina case where an individuals where convicted for trafficking minors and adults"
         },//kentucky
            new TraffickingStat
            {
                StatId=19,
                StateId=19,
                KnownCases = 95,//138victims
                Reported=234,
                Tips="Trafficking cases in Louisiana is moderate and rate of cases per population is moderate. Louisiana's extensive highway system, including Interstate 10, facilitates the movement of traffickers and victims across the state and beyond. A few areas in Louisiana identified, New Orleans, Baton Rouge, and Lake Charles." +
                " In greate detail New Orleans is a Urban center with reported sex trafficking, Baton Rouge has reportts or labor trafficking including domestic servitude, and Lake Charles involves forced labor in various industry's"
            },//Louisiana

            new TraffickingStat
            {
                StateId=20,
                StatId=20,
                KnownCases=36,//78 victims
                Reported=78,
                Tips= "Trafficking cases is lower in Maine and rate of cases per population is moderate, some things to be aware of, both sex and labor trafficking affecting individuals across the state. Rockland(Knox County) has signifigant investigations of sex trafficking in massage parlors mixed with organized crime." +
                " Midcoast region is highest for trafficking in Maine, local organizations report that trafficking often ocurs within community emphasizizng the need for regional awareness. Urban Centers(Portland, Lewiston, Bangor) These cities, being Maine's primary urban areas, are focal points for trafficking due to higher population densisties and increased anonymity "
            },//main
            new TraffickingStat
            {
                StateId=21,
                StatId=21,
                KnownCases=152, //253 victims
                Reported=501,
                Tips="Human trafficking cases in Maryland is high and rate of cases per population is moderate, some things to be aware of The state's strategic location along major transportation corridors and its proximity to large metropolitan areas contribute to its vulnerability. Prince George's County, located near Washington, D.C, and Virginia, the county is a known hotspot for human trafficking. Having areas accessing major transportation routes like I-95, and route 1, along with numerous truck stops, bus depots, train stations, and airports facilitates trafficking activities." +
                " Cecil count's position between Balitmore and Philadelphia, combined with multiple truck stops, a casino, and major higheways, makes it very susceptible to human trafficking." +
                " The easter shore's proximity to transportation routes by land,air, and sea offers many ways for traffickets to operate undetected. The geographic location makes the eastern shore an active area for trafficking activities."
            },//maryland
            new TraffickingStat
            {
                StateId=22,
                StatId=22,
                KnownCases=84,//victims 153
                Reported=263,
                Tips=" Human trafficking cases in Massachusetts is moderate and rate of cases per population is lower, things to be aware of The state's strategic location along major transportation corridors and its diverse population contribute to its vulnerability." +
                " Boston is the states largest city and a major transportation hub, boston is a focal point for trafficking activities. Worchester has reports of both sex and labor trafficking and Springfield has seen trafficking cases targeting vulnerable populations." +
                " Cape Cod and the Islands, have discovered a area of human trafficking of commerical sex and labor trafficking in the region."
            },//Massachuests
            new TraffickingStat
            {
                StateId=23,
                StatId=23,
                KnownCases= 254, //victims 506
                Reported= 779,
                Tips="Human trafficking cases in Michigan's is high and rate of cases per population is high, extensive highway system and proximity to the Canadian border facilitate the movement of traffickers and victims. Detroit is a major transportation hub with extensive airports and highways." +
                " Grand Rapids has many reports of both sex and labor trafficking and Lanising(the state capital) trafficking cases are particularly involving vulnerable populations. Ann Arbor, Kalamzoo, and Mackinac Island these areas have been identified to be hotspots for trafficking as well" +
                " The interstate I-75 running from Ohio border through Detroit and up to the upper Peninsula this is a major corridor used for traffickers, as well as I-94 connecting Detroit to Chicago the highway is a signifigant route for trafficking activities." +
                " Truck stops and rest areas are often used to exploit these locations and move victims discreetly. "
            },//michigan
            new TraffickingStat
            {
                StateId=24,
                StatId=24,
                KnownCases= 73, //victims 108
                Reported=223,
                Tips="Trafficking cases in Minnesota is moderate and rate of cases per population is moderate, things to be aware of Minnesota's infrastructure and proximity to international borders facilitate trafficking activities. I-94 and I-35 connect major cities and seve as corridors for trafficking." +
                " The northern border with Canda provides opportunities for cross-border trafficking. Duluth is an international port and is a notable point for trafficking activities." +
                " Twin cities Metropolitan Area (Hennepin and Ramsey Counties), 60% of sex trafficking victims were identified here, highlighting this area's significance in trafficking activities." +
                " Rochester(Olmsted county) is a regional hub, Rochester has reported trafficking cases, necessitating awareness and vigilance. "
            },//Minesota 
            new TraffickingStat
            {
                StateId=25,
                StatId=25,
                KnownCases=122, //169 victims
                Reported =267,
                Tips="Trafficking cases in Mississippi is high some things to be aware of Mississippi has the highest rate of cases in trafficking (per 100k population) in the United States." +
                " Interstate I-10 this major highway runs through southern Mississippi and is a known corridor for trafficking activities." +
                " Cities like Gulfport and Biloxi, with their ports and proximity to major highways, are susceptible to trafficking operations." +
                " The urban centers like Jackson(state capital) has multiple cases of trafficking, issue's a presence in urban areas"
            },//Mississipi
            new TraffickingStat
            {
                StateId=26,
                StatId=26,
                KnownCases= 249, //victims 356
                Reported= 679,
                Tips="Trafficking in Missouri is moderate and rate of cases per population is very high, things to be aware of Missouri's central location and extensive transportation networks contribute to its vulnerability. Interstate I-70 and I-44 are major corridors for trafficking activities." +
                " St Louis county is a major urban center that reports a signigicant number of trafficking cases. Kansas City is a major metropolitan area with elevated trafficking activity." +
                 " Southwest Missouri (Springfield,Joplin,Branson) this region, along interstate 44, has been identified as a trafficking corridor. Southeast Missouri(Cape Girardeau) are noted for heightened risks of child sex trafficking."
            },//missouri
            new TraffickingStat
            {
                StateId=27,
                StatId=27,
                KnownCases= 25, //victims 50
                Reported= 96,
                Tips="Trafficking cases in Montana is lower and rate of cases per population is high, things to be aware of Montana's vast and rural landscapes can make it challenging to detect and combat trafficking activities. Interstate I-90 and I-15 are major corridors for trafficking activities." +
                " I-90 is known as \"The Truck Stop State \" in trafficking circles, Montana's numerous truck stops along I-90 make it a convenient route for traffickers. Urban centers, cities like Billings, Missoula, Bozeman, and Helena have been a focal point for trafficking operations." +
                " Indigenous communities, are 6.7 percent of Montana's population, cover over 30 percent of missing and murdered persons in the state, highlighting the vulnerability and need for awareness on diverse communities."
            },//Montana
            new TraffickingStat
            {
                StateId=28,
                StatId=28,
                KnownCases= 23, //victims 33
                Reported= 113,
                Tips="Trafficking cases in Nebraska is lower, however, the rate of trafficking cases per population is higher. Things to be aware of Nebraska's central location and extensive transportation networks contribute to its vulnerability. Interstate I-80 and I-29 are major corridors for trafficking activities. Urban centers, like Omaha and Lincoln have reported significant trafficking activities." +
                " Rural communities, towns such as Hastings, Adams, Clay, Nuckolls, Webster, and Thayer counties have experienced several trafficking incidents."
            },//nebraska 
            new TraffickingStat
            {
                StateId=29,
                StatId=29,
                KnownCases= 189, //victims 449
                Reported= 508,
                Tips=" Trafficking cases in Nevada is high and the rate of trafficking cases per population is the second highest in the country. Things to be aware of Urban centers, Las Vegas(Clark County) and Reno(Washoe County) are hotspots for trafficking due to their large populations, tourism, and trasient visitor base. " +
                " Interstate 15 runs through Las Vegas, connecting Southern California to Utah and I-80 traverses the northern part of the state linking California to the Midwest. Both of these interstates I-15 and I-80 facilitate the movement of traffickers and victims across state lines."
            },//nevada
            new TraffickingStat
            {
                StateId=30,
                StatId=30,
                KnownCases= 29, //victims 51
                Reported= 76,
                Tips=" Trafficking in New Hampshire is low, things to be aware of there are lots of highways and infrastructure making trafficking harder to detect. Be aware of rest stops, bus stations, and remote locations." +
                " Interstate highways I-89, I-93, I-95, U.S.Route 3, these routes make it easier to move victims across cities and states. For example I-93, connects New Hampshire to Massachusetts, a state with large urban centers like Boston(a trafficking hub)." +
                " Manchester is the largest city and a transportation hub, Nashua is close to Massachusetts border and has a major highway I-95, PortsMouth is costal and has access to maritime routes, and Concord has major highways passing through I-93, I-89.  "
            },//new hampshire
            new TraffickingStat
            {
                StateId=31,
                StatId=31,
                KnownCases= 170, //victims 246
                Reported= 480,
                Tips ="Trafficking cases in New Jersey are high, however, the rate of cases per population is low. Things to be aware of in New Jersey, largely due to its dense population and strategic location along the I-95 corridor, which connects major metropolitan areas such as New York City, Philadelphia, and Baltimore. " +
                " Service areas and safety rests along interstates and highways, particularly I-95 are hotspots. Newark(Essex county) a very large population and major transportation hub, has been a sit for trafficking operations of many cases involving minors exploited online and housed in local hotels and rentals." +
                " Jersey city(Hudson county), Trenton(Mercer county), Atlanitic city, Lakewood(Ocean county) have all been linked to human trafficking involvement and many cases of immigrant abuse."
            },//new jersey 
            new TraffickingStat
            {
                StatId=32,
                StateId=32,
                KnownCases= 40, //victims 92
                Reported= 200,
                Tips="In New Mexico trafficking cases are lower and the rate of cases to population is moderate. Things to be aware of in New Mexico, with certain areas and transportation routes being particularly vulnerable due to their strategic locations, infrastructure, and socio-economic factors." +
                " Albequerque is the states largest city and serves as a major hub for commerce and transportation. Its central location along major highways and proximity to Mexico border makes it a focal point for human trafficking activities. " +
                " Farminington known for having illicit massage parlors and other establishments linked to trafficking. Southern border areas (Las Cruces, Sunland Park) these regions are adjacent to Mexico border, making it vulnerable to cross-border trafficking activities." +
                " Interstates with high trafficking activity in New mexico, I-40 runs east-west connecting Albuquerque to cities like Amarillo, Texas, and Flagstaf, Arizona and I-25 connects Albuquerque to Denver, Colorado and Las cruces, New Mexico."
            },//new mexico 
            new TraffickingStat
            {
                StatId=33,
                StateId=33,
                KnownCases= 412, //victims 845
                Reported= 1212,
                Tips="Trafficking cases in New York are very high, however, the rate of cases per population is moderate. Things to be aware of in New York, New York City is a major transportation hub with extensive airports and highways. New York City is the largest city, with extensive public trasit systems, and major airports make this a focal point for human trafficking." +
                " Long Island and Lower Hudson Valley there is a presence of illicit massage parlors and other establishments linked to trafficking activites. Upstate New York is less densely populated, and serves as transit points for trafficking activites due to major highways and proximity to the Candian Border." +
                " Major Highways of concern I-87 runs north-south from New York city to canadian border, I-95 runs easter seaboard, connecting New York city and other major cities."
            },//New York 
            new TraffickingStat
            {
                StatId=34,
                StateId=34,
                KnownCases= 235, //victims 394
                Reported= 684,
                Tips ="Trafficking in North Carolina is high and the rate of trafficking per population is moderate. Things to be aware of high traffic and infrastructure leave critical areas for Human trafficking in NC." +
                " Charlotte, the largest city in North carolina, an extensive public trasit system and major highways make it a focal point for trafficking. The interchange of Sugar Creek Road and Reagan Drive near I-85 is notorious for addiction, homelessness, and human trafficking. The area has numerous motels and is a known hotspot for such activities." +
                " Greensboro's position as a transportation hub with access to major highways and bus routes makes it susceptible to trafficking activities. Major interstate highways to be aware of I-85 and I-40 connect major cities and have high traffick volume making them major corridors for trafficking activities."
            },//north carolina 
            new TraffickingStat
            {
                StatId=35,
                StateId=35,
                KnownCases= 14, //victims 24
                Reported= 56,
                Tips ="Trafficking cases in North Dakota is low and cases per population is moderate. Things to be aware of Willston and the Bakken Oil Region lead to an explotitation of labor trafficking." +
                " Fargo is the largest city, The urban setting places it among major highways and makes it a focal point for trafficking. Miniot, the presence of military installations and transient population can increase the risk of trafficking." +
                " major transportation routes that facilitate trafficking I-94, U.S Route 2, U.S Route 83, all serve as major corridors for trafficking due to their direct routes across North Dakota. "
            },//North dakota 
            new TraffickingStat
            {
                StatId=36,
                StateId=36,
                KnownCases= 254, //victims 458
                Reported= 810,
                Tips="Trafficking cases in Ohio is high and the cases per population is moderate. Things to be aware of Columbus, Cleveland, Cincinnati, Dayton, and Appalachian Ohio." +
                " Columbus is the states capital and has a high population, significant trasient populations, such as Port Columbus International Airport and extensive interstate connections make this a focal point for trafficking activities. Clevelands proximity to state borders and transportation infrastructure make this a critical point for trafficking activities." +
                 " Major highways to be aware of I-75 and I-70 connect major cities, I-90 has a close proximity to international borders, making these critical points for trafficking. "
            },//Ohio 
            new TraffickingStat
            {
                StatId=37,
                StateId=37,
                KnownCases= 68, //victims 138
                Reported= 310,
                Tips="Traffiking cases in Oklahoma is moderate and the cases per population is slightly high. Things to be aware of Oklahoma’s mix of urban and rural areas, major transportation routes, and high-event locations can contribute to the issue. " +
                " Oklahoma City and Tulsa are the largest cities, and human trafficking can be more prevalent in these areas due to higher population density, large events, and the availability of commercial sexual exploitation venues." +
                " Major highways to be aware of I-35, I-44, and I-40 are significant highways that run through Oklahoma, making the state a key location for traffickers to transport victims across state lines. Rest stops and truck stops along these highways are common areas where trafficking can occur"
            },//Oklahoma
            new TraffickingStat
            {
                StatId=38,
                StateId=38,
                KnownCases= 132, //victims 248
                Reported= 461,
                Tips="Trafficking cases in Oregon is high and the cases per population is also high. Things to be aware of Portland, Salem, Eugene, and Medford are the largest cities in Oregon and have been identified as areas with higher trafficking activity." +
                " Portland's Waterfront, the Oregon Coast, and Mount Hood. These areas can attract large numbers of people, and traffickers may exploit tourists and use these events as cover for trafficking activity. Major highways to be aware of I-5 connects major cities, I-84 and U.S Route 101 coneect oregon to neighboring states, making them common routes with high trafficking activities."
            },//oregon
            new TraffickingStat
            {
                StatId=39,
                StateId=39,
                KnownCases= 220, //victims 469
                Reported= 606,
                Tips="Trafficking cases in Pennsylvania is high and the cases per population is moderate. Things to be aware of Philadelphia, Pittsburgh, Allentown, Erie, and Lancaster are the largest cities in Pennsylvania and have been identified as areas with higher trafficking activity." +
                "Philadelphia is a major transportation hub with extensive airports and highways. Pittsburgh is a major metropolitan with a Urban enviornment and access to interstate highways makes it a hotspot for trafficking. Common tourist attractions like Philadelphia’s historical landmarks, Hersheypark, and the Pocono Mountains, attract and leave a disguise for human traffickicking activity." +
                "Major highways to be aware of I-76, I-95, I-81, and I-80 are significant highways that run through Pennsylvania, making the state a key location for traffickers to transport victims across state lines. Rest stops and truck stops along these highways are common areas where trafficking can occur"
            },//Pennsylvania
            new TraffickingStat
            {
                StatId=40,
                StateId=40,
                KnownCases= 13, //victims 24
                Reported= 34,
                Tips="Trafficking cases in Rhode Island is low and the cases per population is low. Things to be aware of Providence, Warwick, Cranston, Pawtucket, and East Providence are the largest cities in Rhode Island and have been identified as areas with higher trafficking activity." +
                    "Providence is home to many hotels, bars and entertainment venues exploited by traffickers. Warwick is second largest city and includes major highways and the T.F Green Airport, a significant transportation hub." +
                "Major highways to be aware of I-95 and I-195 connect Rhode Island to other Major states and are key transportation corridors for traffickers."
                },// Rhode Island
            new TraffickingStat
            {
                StateId=41,
                StatId=41,
                KnownCases= 20, //victims 36
                Reported= 50,
                Tips="Trafficking cases in South Carolina is low and the cases per population is moderate. Things to be aware of Charleston, Columbia, Greenville, Myrtle Beach, and Spartanburg are the largest cities in South Carolina and have been identified as areas with higher trafficking activity. Charelston is a major port city, with tourism, shipping indusry's, access to major highways, and major events and conventions making this a hotspot for trafficking." +
                " Due to its large hotel and resort industry, entertainment venues, and seasonal population increases, Myrtle Beach and Hilton Head Island, can be an area of vulnerability for human trafficking. Interstate highways to be aware of I-95, I-26, and I-20 connect major states making them critical hotspots for trafficking."
            },//sputh carolina
            new TraffickingStat
            {
                StateId=42,
                StatId=42,
                KnownCases= 17, //victims 20
                Reported= 53,
                Tips="Trafficking cases in South Dakota is low and the cases per population is slightly high. Things to be aware of Sioux Falls, Rapid City, Aberdeen, Brookings, and Mitchell are the largest cities in South Dakota and have been identified as areas with higher trafficking activity. Sioux Falls is the largest city, has a high population density, and location to the states border make Sioux a focal point for trafficking activities." +
                " Rapid City is another common trafficking destination, It is a gateway to the Black Hills region, which is a popular tourist destination. This tourism, combined with nearby attractions like Mount Rushmore, can make it a potential area for exploitation." +
                " Major interstate highways to be aware of I-90 and I-29 connect to other major states, and U.S 212 connects to small towns that may be exploited and used for cover and major transportation hubs. "
            },//south dakota 
            new TraffickingStat
            {
                StateId=43,
                StatId=43,
                KnownCases= 900, //victims 1723
                Reported= 2373,
                Tips ="Trafficking cases in Texas is extremely high and cases rate per population is high. Things to be aware of  in Texas, one of the largest and most diverse states in the U.S. Due to its size, population, and proximity to the U.S.-Mexico border, Texas is particularly vulnerable to both sex trafficking and labor trafficking." +
                " Houstan is the largest city annd a hub for both sex and labor trafficking. ith its large population, international port, and significant immigrant population, Houston is a hotspot for human trafficking activities. Dallas is a major urban center with a large population and a booming economy. Its extensive transportation networks, including Dallas/Fort Worth International Airport, make it an easy target for traffickers. Dallas is known for being one of the top cities in the U.S. for human trafficking." +
                " Located near the U.S.-Mexico border, San Antonio has a high population of vulnerable immigrant populations, which traffickers often exploit. U.S.-Mexico Border: Texas shares a long border with Mexico, making it a key entry point for trafficking victims into the United States. Laredo, McAllen, Brownsville, and El Paso are some of the major border towns where traffickers can exploit the large number of immigrants seeking a better life. " +
                " Major highways to be aware of I-10 runs across Texas to other state borders, I-20 goes across east-west Texas, I-35 connects north-south Texas, and U.S Highway 281 links key cities and border towns, these are the most common routes with trafficking activity in Texas. "
            },//Texas 
             new TraffickingStat
            {
                StatId = 44,
                StateId=44,
                KnownCases= 97, //victims 305
                Reported= 269,
                Tips="Trafficking cases in utah is modertate and rate of cases per population is also moderate. Things to be aware of Utah's position along major interstate highways, such as I-15 and I-80, facilitates the movement of traffickers and victims. These routes connect Utah to other states, making it a transit and destination point for trafficking activities" +
                 " Salt lake city is Utah's capital and serves as a central hub for trafficking activities. Utah has some history with sex trafficking under the guise of \"religous purposes \", Utah county recently had a few new cases claiming to be \"healing circles\" in Utah county."
            },//Utah 
             new TraffickingStat
             {
                StateId = 45,
                StatId=45,
                KnownCases= 7, //victims 10
                Reported= 19,
                Tips="Trafficking cases in Vermont is low and rate of cases per population is moderate. Things to be aware of Vermont's rural nature and small population can make it challenging to detect and combat trafficking activities. Interstate I-89, I-91, and U.S Route 7 are major corridors for trafficking activities." +
                 " Vermont is considered a \"pass-through\" and \"recruitment \"state for trafficking. Traffickers often move victims through Vermont because it borders Canada and is close to major cities like Boston and New York. Be aware of Burlington(Vermonts largest city), reports of trafficking often linked to transient populations and the local drug trade." +
                 " St Albans is close to Canadian border and used for cross-border movement and Brattleboro located alont I-91 and seen as a transit point for trafficking moving north-south."
             },//vermont
             new TraffickingStat
             {
                StateId=46,
                StatId=46,
                KnownCases= 157, //victims 264
                Reported= 527,
                Tips="Trafficking cases in Virginia are high and rate of cases per population is moderate.Things to be aware of the state's extensive transportation networks, proximity to major cities, and diverse industries contribute to its vulnerability. Northern Virginia (Tysons Corner, Fairfax, Herndon, Alexandria), is Close to DC, has big money areas, international populations, lots of hotels and highways that make it a hotspot for trafficking." +
                 " Virginia Beach is a tourist scene with beaches, hotels, and tourist attractions all these factor in a high sex trafficking risk. Norfolk has a military population and also shipping ports, making it easier to smuggle victims. Hampton and Henrico have drug related problems tied to trafficking. Roanoke county has Opioid crisis, cheap motels near highways, rural to urban trafficking movement. " +
                 " Major highways to be aware of I-95, I-81, I-64, and I-66 makes it easier to move victims acrost east coast quickly. "
             },//Virginia
             new TraffickingStat
             {
                 StatId=47,
                 StateId=47,
                 KnownCases= 202, //victims 367
                 Reported= 582,
                 Tips="Trafficking cases in Washington are high and rate of cases per population is also high. Things to be aware of Washington's extensive transportation networks, proximity to major cities, and diverse industries contribute to its vulnerability. Seattle is the largest city and a major transportation hub with extensive airports and highways,. In Seatle be aware of Aurora Avenue known hotspot for steet-level sex trafficking, particularly minors and the Sea-Tac international Airport and port of Seattle serve as major transit points." +
                 " Spokane county located near Idaho border, has experiences of trafficking activites along I-90. Yakima & Tri-Cities (Yakima, Benton, Franklin Counties) Agricultural regions where labor trafficking is prevalent, especially among migrant workers." +
                 " Interstate 5 facilitates easy movement from Mexico to Canada making cities along this route vulnerable. "
                },//washington
             new TraffickingStat
             {
                 StateId=48,
                 StatId=48,
                 KnownCases= 29, //victims 67
                 Reported= 73,
                 Tips="Trafficking cases in West Virginia is low and rate of cases per population is moderate. Things to be aware of West Virginia's rural nature and small population can make it challenging to detect and combat trafficking activities. Interstate I-64, I-77, I-81 and U.S Route 19 are major corridors for trafficking activities." +
                  " Be aware of Charleston(West Virginia's capital) has a high number of trafficking cases, often linked to drug addiction and poverty. Huntington is close to Ohio border and used for cross-border movement. Morgantown is a college town with a transient population, making it vulnerable to trafficking activities."
             },//west virginia
             new TraffickingStat
             {
                 StatId=49,
                 StateId=49,
                 KnownCases= 109, //victims 211
                 Reported= 256,
                 Tips="Trafficking cases in Wisconsin is low and rate of cases per population is moderate. Things to be aware of Wisconsin's rural nature and small population can make it challenging to detect and combat trafficking activities. Interstate I-90, I-43, I-94, and U.S Route 41 are major corridors for trafficking activities." +
                        " Milwaukee is a top trafficking spot in the state with heavy gang activity and major highways, since its close to Chicago, Milwaukee used is a key route for traffickers. Madison is a college town, with a vulnerable population, I-90/I-94 make it easy to smuggle victims in and out." +
                       " Kenosha right between Milwakee and Chicago heavy trafficking along I-94 corridor, hotels and truck stops are interstate risk areas. "
             },//wisconsin
             new TraffickingStat
             {
                 StatId=50,
                    StateId=50,
                    KnownCases= 12, //victims 22
                    Reported= 25,
                    Tips="Trafficking cases in Wyoming is low and rate of cases per population is moderate. Things to be aware of Wyoming is very rural — traffickers can hide victims in remote areas with little law enforcement or public detection. Interstate I-80, I-25, and U.S Route 287 are major corridors for trafficking activities." +
                          " Cheyenne is the largest city and near Colorado bordor there is heaby traffic along I-80 and I-25 and many remote locations(hotes, truck stops) traffickers use/" +
                          " Casper(Natrona county) Center of the state, crossroads of I-25 and several highways, with an oil industry presence and transient workers contribute to risk of trafficking."
             }//Wyoming

        };// end of trafficking stat list 
            [HttpGet]
            public IActionResult MappingHotspot()
            {
                ViewBag.States = new SelectList(State, "StateId", "Name");

                return View();
            }

            [HttpGet]
            public JsonResult GetStats(int stateId)
            {
                var stat = Stats.FirstOrDefault(m => m.StateId == stateId);

                if (stat == null)
                {
                    return Json(new { KnownCases = 0, Reported = 0, Tips = "No available data." });
                }

                return Json(new
                {
                    stat.KnownCases,
                    stat.Reported,
                    stat.Tips
                });
            }
        }
    
}

