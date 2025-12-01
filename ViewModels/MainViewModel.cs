namespace FoodReview.ViewModels
{
    using FoodReview.Models;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;
    using System.Windows.Controls;
    using System.Windows.Input;

    public class MainViewModel : INotifyPropertyChanged
    {
        private const int PageSize = 5;
        private int _currentIndex = 0;

        public ObservableCollection<ShortVideo> Videos { get; set; } = new();
        public ObservableCollection<ShortVideo> VisibleVideos { get; set; } = new();

        private ShortVideo _selectedVideo;
        public ShortVideo SelectedVideo
        {
            get => _selectedVideo;
            set
            {
                _selectedVideo = value;
                OnPropertyChanged(nameof(SelectedVideo));
            }
        }

        public ICommand NextCommand { get; }
        public ICommand PrevCommand { get; }

        public string Query { get; set; } = "";

        public MainViewModel()
        {
            LoadMockVideos();
            UpdateVisible();

            SelectedVideo = VisibleVideos.FirstOrDefault();

            NextCommand = new RelayCommand(_ => Next(), _ => CanNext());
            PrevCommand = new RelayCommand(_ => Prev(), _ => CanPrev());
        }

        private void LoadMockVideos()
        {
            Videos.Add(new ShortVideo
            {
                Title = "Mỳ Xào Cay Trùng Khánh",
                Channel = "@trinhbapshowvn",
                ThumbnailUrl = "https://comichefhome.vn/wp-content/uploads/2023/03/My-tron-Trung-Khanh-1.jpg",
                ViSummary = "Món mì xào cay nồng nổi tiếng của Trùng Khánh, sợi mì mềm nhưng dai, thấm đều sốt ớt và tiêu Tứ Xuyên. Mùi thơm bốc lên nức mũi với vị cay tê đặc trưng. Ăn kèm rau mầm và thịt bò giúp tổng thể món ăn thêm hài hòa.",
                EnSummary = "A famous spicy stir-fried noodle dish from Chongqing with chewy noodles coated in Sichuan chili and peppercorn sauce. The aroma is bold and mouthwatering, with a distinctive numbing heat. Served with crunchy bean sprouts and tender beef for balance."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Bún Riêu Hàng Cốt 20K",
                Channel = "@ansaphanoi",
                ThumbnailUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQSqdJG0hTHd_y4rJyIPzfVOc4biT2EzVU4ng&s",
                ViSummary = "Tô bún riêu giá rẻ nhưng chất lượng bất ngờ với riêu cua thơm, nước dùng trong và ngọt từ xương. Rau sống ăn kèm tươi xanh, thêm chút mắm tôm tạo nên hương vị đậm đà khó quên. Một lựa chọn hoàn hảo cho bữa sáng nhanh gọn.",
                EnSummary = "A surprisingly flavorful crab noodle soup despite its low price. The broth is clear and sweet from simmered bones, topped with fragrant crab paste. Fresh herbs and a hint of shrimp paste elevate the taste, making it a perfect quick breakfast."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Cua Sốt Dì Ba",
                Channel = "@khainhampha",
                ThumbnailUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRXfNZZJWFGScY_2GLtPuDGZqObCKk_wXKBpA&s",
                ViSummary = "Món cua sốt đặc biệt của dì Ba nổi tiếng với lớp sốt đậm đà, cay nhẹ và thơm vị sả tỏi. Thịt cua chắc ngọt, hòa quyện hoàn hảo với nước sốt sánh mịn. Đây là món ăn gây nghiện cho những ai yêu hải sản.",
                EnSummary = "Aunt Ba’s signature crab dish is known for its rich, aromatic sauce with hints of lemongrass and garlic. The crab meat is sweet and firm, soaking up the flavorful glaze. A must-try for seafood lovers."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Tokbokki Hàn Quốc Cay Ngọt",
                Channel = "@kfoodvietnam",
                ThumbnailUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS7Sfo7po-IeQVX2wrf7K4hm7r-7NbJiHY5dw&s",
                ViSummary = "Tokbokki với bánh gạo mềm dẻo kết hợp cùng sốt gochujang cay ngọt đậm đà. Món ăn nóng hổi, sánh quyện, thường được ăn cùng chả cá và trứng. Đây là món ăn đường phố được giới trẻ Hàn Quốc vô cùng yêu thích.",
                EnSummary = "Korean tteokbokki with chewy rice cakes tossed in a rich sweet-spicy gochujang sauce. Served hot with fish cakes and boiled eggs, this iconic street food is beloved by young people across Korea."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Cơm Tấm Sườn Bì Chả Sài Gòn",
                Channel = "@saigonfoodlife",
                ThumbnailUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS03D3gzDYzWws3V3jc8JkrrDVb4v0EREstEw&s",
                ViSummary = "Đĩa cơm tấm chuẩn vị Sài Gòn với sườn nướng vàng thơm, bì trộn thính mềm và chả trứng béo bùi. Tất cả hòa quyện cùng nước mắm chua ngọt làm bữa ăn trở nên trọn vẹn. Hương vị quen thuộc nhưng luôn khiến thực khách nhớ mãi.",
                EnSummary = "A classic Saigon broken rice dish featuring fragrant grilled pork, thinly shredded pork skin, and rich steamed egg meatloaf. Paired with sweet-sour fish sauce, every bite is comforting and memorable."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Phở Bò Tái Lăn Hà Nội",
                Channel = "@phohanoi_origin",
                ThumbnailUrl = "https://monngonmoingay.com/wp-content/uploads/2019/03/pho-bo-bap-hoa-500.jpg",
                ViSummary = "Phở bò tái lăn với thịt bò được xào nhanh trên lửa lớn giúp giữ độ mềm ngọt. Nước dùng trong, thơm nức mùi quế hồi và hành nướng. Tô phở đưa đến cảm giác vừa truyền thống vừa đậm đà khó cưỡng.",
                EnSummary = "Hanoi-style pho with stir-seared rare beef that stays tender and juicy. The broth is clear yet full of aroma from star anise and roasted onions. A perfect balance of tradition and flavorful depth."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Bánh Mì Thịt Nướng Sài Gòn",
                Channel = "@streetfoodvn",
                ThumbnailUrl = "https://photo.znews.vn/w660/Uploaded/spivpdiv/2020_07_29/IMG_6797.jpg",
                ViSummary = "Ổ bánh mì giòn rụm được kẹp thịt nướng ướp đậm đà, thêm đồ chua và rau thơm tạo nên hương vị tươi mới. Nước mỡ từ thịt thấm vào ruột bánh mềm tạo cảm giác béo nhẹ rất dễ ghiền. Một biểu tượng ẩm thực Việt Nam.",
                EnSummary = "A crispy Vietnamese baguette filled with flavorful grilled pork, pickled vegetables, and fresh herbs. The juices soak into the soft inner bread, adding richness. Truly an iconic Vietnamese street food."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Gỏi Cuốn Tôm Thịt",
                Channel = "@eatcleanvn",
                ThumbnailUrl = "https://heyyofoods.com/wp-content/uploads/2024/03/4-4.jpg",
                ViSummary = "Gỏi cuốn với tôm, thịt, bún và rau sống cuộn trong bánh tráng mềm. Khi chấm cùng nước mắm hoặc tương đậu phộng, hương vị trở nên hài hòa và mát lành. Đây là lựa chọn lành mạnh nhưng vẫn rất ngon miệng.",
                EnSummary = "Fresh spring rolls wrapped with shrimp, pork, rice noodles, and herbs inside soft rice paper. Dipped in fish sauce or peanut sauce, the flavors are light, refreshing, and surprisingly satisfying."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Bánh Xèo Miền Tây",
                Channel = "@vietnametrip",
                ThumbnailUrl = "https://www.huongnghiepaau.com/wp-content/uploads/2024/09/meo-do-banh-xeo-mien-tay-gion-lau.jpg",
                ViSummary = "Bánh xèo giòn rụm với nhân tôm, thịt và giá đỗ. Khi cuốn cùng rau sống và chấm nước mắm, vị béo giòn hòa quyện với vị chua ngọt tạo nên trải nghiệm khó quên. Món ăn đặc trưng của miền Tây Việt Nam.",
                EnSummary = "Crispy Mekong-style Vietnamese pancake filled with shrimp, pork, and bean sprouts. Wrapped in fresh greens and dipped in sweet fish sauce, it's a delightful mix of crunchy, savory, and tangy flavors."
            });

            Videos.Add(new ShortVideo
            {
                Title = "Hủ Tiếu Nam Vang",
                Channel = "@saigonnoodlehouse",
                ThumbnailUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTU8_l0MfjddU_Hq-O1inc0nOcveaSW3pxxZw&s",
                ViSummary = "Hủ tiếu Nam Vang với sợi hủ tiếu trong, dai nhẹ, ăn cùng tôm, thịt bằm và lòng heo. Nước dùng thanh ngọt nhưng đậm đà, mang hương vị độc đáo kết hợp giữa Việt Nam, Campuchia và Trung Hoa.",
                EnSummary = "Nam Vang noodle soup with clear chewy noodles, shrimp, minced pork, and pork offal. The broth is light yet flavorful, representing a blend of Vietnamese, Cambodian, and Chinese culinary influences."
            });

        }

        private void UpdateVisible()
        {
            VisibleVideos.Clear();

            for (int i = _currentIndex; i < _currentIndex + PageSize && i < Videos.Count; i++)
                VisibleVideos.Add(Videos[i]);

            SelectedVideo = VisibleVideos.FirstOrDefault();

            OnPropertyChanged(nameof(VisibleVideos));
        }

        private bool CanNext() => _currentIndex + PageSize < Videos.Count;
        private bool CanPrev() => _currentIndex > 0;

        private void Next()
        {
            if (!CanNext()) return;
            _currentIndex++;
            UpdateVisible();
        }

        private void Prev()
        {
            if (!CanPrev()) return;
            _currentIndex--;
            UpdateVisible();
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
