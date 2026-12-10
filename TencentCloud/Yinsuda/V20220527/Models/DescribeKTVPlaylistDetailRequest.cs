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

namespace TencentCloud.Yinsuda.V20220527.Models
{
    using System.Collections.Generic;

    public class DescribeKTVPlaylistDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// 用户标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 歌单 Id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaylistId")]
        public string PlaylistId{ get; set; }

        /// <summary>
        /// 滚动标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScrollToken")]
        public string ScrollToken{ get; set; }

        /// <summary>
        /// 返回条数，默认：20，最大：50。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 权益过滤，取值有：
        /// <li>Play：可播；</li>
        /// <li>Sing：可唱。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RightFilters")]
        public string[] RightFilters{ get; set; }

        /// <summary>
        /// 播放场景。默认为Chat
        /// <li>Live：直播</li><li>Chat：语聊</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayScene")]
        public string PlayScene{ get; set; }

        /// <summary>
        /// 物料过滤，取值有：
        /// <li>Lyrics：含有歌词；</li>
        /// <li>Midi：含有音高线。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialFilters")]
        public string[] MaterialFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "PlaylistId", this.PlaylistId);
            this.SetParamSimple(map, prefix + "ScrollToken", this.ScrollToken);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "RightFilters.", this.RightFilters);
            this.SetParamSimple(map, prefix + "PlayScene", this.PlayScene);
            this.SetParamArraySimple(map, prefix + "MaterialFilters.", this.MaterialFilters);
        }
    }
}

