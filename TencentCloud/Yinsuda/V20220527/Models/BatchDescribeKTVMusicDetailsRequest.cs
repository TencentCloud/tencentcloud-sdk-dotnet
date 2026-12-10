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

    public class BatchDescribeKTVMusicDetailsRequest : TencentCloud.Common.AbstractModel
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
        /// 歌曲 Id 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MusicIds")]
        public string[] MusicIds{ get; set; }

        /// <summary>
        /// 播放场景。默认为Chat
        /// <li>Live：直播</li><li>Chat：语聊</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayScene")]
        public string PlayScene{ get; set; }

        /// <summary>
        /// 玩家用户标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GuestUserId")]
        public string GuestUserId{ get; set; }

        /// <summary>
        /// 房间Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamArraySimple(map, prefix + "MusicIds.", this.MusicIds);
            this.SetParamSimple(map, prefix + "PlayScene", this.PlayScene);
            this.SetParamSimple(map, prefix + "GuestUserId", this.GuestUserId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
        }
    }
}

