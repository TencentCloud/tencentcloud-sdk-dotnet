/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ame.V20190916.Models
{
    using System.Collections.Generic;

    public class KTVSingerInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 歌手id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingerId")]
        public string SingerId{ get; set; }

        /// <summary>
        /// 歌手名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 歌手性别: 男，女，组合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public string Gender{ get; set; }

        /// <summary>
        /// 地区: 大陆，港台，欧美，日本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// 歌曲数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MusicCount")]
        public long? MusicCount{ get; set; }

        /// <summary>
        /// 歌曲总播放次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayCount")]
        public long? PlayCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SingerId", this.SingerId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "MusicCount", this.MusicCount);
            this.SetParamSimple(map, prefix + "PlayCount", this.PlayCount);
        }
    }
}

