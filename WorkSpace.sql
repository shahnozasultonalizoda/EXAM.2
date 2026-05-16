create table companies
(
	id serial primary key,
	name varchar(255) not null,
	phone varchar (50) not null,
	email varchar(255) not null,
	createdAt timestamp  default now()
);

create table rooms
(
	id serial primary key,
	name varchar(255) not null,
	capacity int,
	pricePerHour decimal(10,2),
	createdAt timestamp  default now()
);


create table workspaces
(
	id serial primary key,
	roomId int references rooms(id),
	name varchar(100) not null,
	type varchar (50) not null,
	createdAt timestamp  default now()
	
);

create table bookings
(
	id serial primary key,
	companyId int references companies(id),
	workspaceId int references workspaces(id),
	bookingDate timestamp,
	startTime time,
	endTime time,
	totalPrice decimal(10,2),
	status varchar(50),
	createdAt timestamp  default now()
	
)

INSERT INTO companies(name, phone, email, createdAt)
VALUES
('SoftClub', '+992900000001', 'softclub@mail.com', now()),
('Alif Tech', '+992900000002', 'alif@mail.com', now()),
('DC Bank', '+992900000003', 'dc@mail.com', now());


INSERT INTO rooms(name, capacity, pricePerHour, createdAt)
VALUES
('Open Space', 20, 10, now()),
('Meeting Room', 8, 20, now()),
('Conference Room', 40, 50, now());


INSERT INTO workspaces(roomId, name, type, createdAt)
VALUES
(1, 'Desk 1', 'desk', now()),
(1, 'Desk 2', 'desk', now()),
(2, 'Table 1', 'meeting', now()),
(2, 'Table 2', 'meeting', now());


INSERT INTO bookings(companyId, workspaceId, bookingDate, startTime, endTime, totalPrice, status, createdAt)
VALUES
(1,1,'2026-03-01','10:00','12:00',20,'confirmed',now()),
(2,3,'2026-03-01','13:00','15:00',40,'confirmed',now()),
(3,2,'2026-03-02','09:00','11:00',20,'pending',now());







