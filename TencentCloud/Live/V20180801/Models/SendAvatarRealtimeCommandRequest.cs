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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class SendAvatarRealtimeCommandRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通道ID，通常是实时会话直播流ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>切换形象时的形象图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>实时会话切换形象命令</p><p>枚举值：</p><ul><li>switch_avatar： 切换形象</li><li>baseline_reset： 复位</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string Command{ get; set; }

        /// <summary>
        /// <p>是否形象准备好就切</p><p>枚举值：</p><ul><li>false： 转场视频播完再切</li><li>true： 形象准备就绪就切</li></ul><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchOnReady")]
        public string SwitchOnReady{ get; set; }

        /// <summary>
        /// <p>转场视频</p><p>最大支持十个转场视频</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchVideos")]
        public string[] SwitchVideos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "Command", this.Command);
            this.SetParamSimple(map, prefix + "SwitchOnReady", this.SwitchOnReady);
            this.SetParamArraySimple(map, prefix + "SwitchVideos.", this.SwitchVideos);
        }
    }
}

