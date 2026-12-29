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

    public class CreateManagedRealtimeSessionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通道ID，这里是待编辑的直播流的源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>各种编辑场景的参考图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>数字人的人设</p><p>只指导数字人表现，最多 5 万字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persona")]
        public string Persona{ get; set; }

        /// <summary>
        /// <p>待机动作：不传则沿用平台默认</p><p>枚举值：</p><ul><li>true： 开启</li><li>false： 关闭</li></ul><p>默认值：true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleMotionEnabled")]
        public string IdleMotionEnabled{ get; set; }

        /// <summary>
        /// <p>输出的分辨率</p><p>枚举值：</p><ul><li>720p： 默认</li><li>1080p： 1080p</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// <p>实时会话视频转推的目的地址</p><p>可以为空，最多支持五个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RtmpUrls")]
        public string[] RtmpUrls{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "Persona", this.Persona);
            this.SetParamSimple(map, prefix + "IdleMotionEnabled", this.IdleMotionEnabled);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamArraySimple(map, prefix + "RtmpUrls.", this.RtmpUrls);
        }
    }
}

