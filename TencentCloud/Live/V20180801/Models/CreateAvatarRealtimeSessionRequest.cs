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

    public class CreateAvatarRealtimeSessionRequest : TencentCloud.Common.AbstractModel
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
        /// <p>实时会话模型</p><p>枚举值：</p><ul><li>V-avatar-s2： avatar-s2</li><li>V-avatar-s3： avatar-s3</li></ul><p>默认值：V-avatar-s2</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>创建的实时会话，是否支持动作设置</p><p>枚举值：</p><ul><li>true： 支持</li><li>false： 不支持</li></ul><p>默认值：true</p><p>只V-avatar-s2支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionEnabled")]
        public bool? ActionEnabled{ get; set; }

        /// <summary>
        /// <p>动作库ID，其中0个系统自带动作库</p><p>默认值：0</p><p>只V-avatar-s2模型支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionLibraryId")]
        public string ActionLibraryId{ get; set; }

        /// <summary>
        /// <p>内容安全审核</p><p>枚举值：</p><ul><li>disabled： 不审核</li><li>strict： 开启审核</li></ul><p>默认值：disabled</p><p>只V-avatar-s2模型支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Moderation")]
        public string Moderation{ get; set; }

        /// <summary>
        /// <p>待机动作</p><p>枚举值：</p><ul><li>true： 开启</li><li>false： 关闭</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleMotionEnabled")]
        public string IdleMotionEnabled{ get; set; }

        /// <summary>
        /// <p>转推目标地址：把数字人画面推到客户自己直播账号的推流地址，只支持 rtmp</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishCdnUrl")]
        public string PublishCdnUrl{ get; set; }

        /// <summary>
        /// <p>实时会话数字人人设</p><p>只有V-avatar-s3模型支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persona")]
        public string Persona{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "ActionEnabled", this.ActionEnabled);
            this.SetParamSimple(map, prefix + "ActionLibraryId", this.ActionLibraryId);
            this.SetParamSimple(map, prefix + "Moderation", this.Moderation);
            this.SetParamSimple(map, prefix + "IdleMotionEnabled", this.IdleMotionEnabled);
            this.SetParamSimple(map, prefix + "PublishCdnUrl", this.PublishCdnUrl);
            this.SetParamSimple(map, prefix + "Persona", this.Persona);
        }
    }
}

