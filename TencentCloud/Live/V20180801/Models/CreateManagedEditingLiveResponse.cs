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

    public class CreateManagedEditingLiveResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实时编辑会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveId")]
        public string LiveId{ get; set; }

        /// <summary>
        /// <p>实时编辑会话的状态</p><p>枚举值：</p><ul><li>waiting： 等待中</li><li>on_live： 直播中</li><li>ending： 结束中</li><li>ended： 已结束</li><li>prepared： 准备中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>通道ID，这里是待编辑的直播流的源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>当前使用的模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>返回的托管rtc房间信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rtc")]
        public LiveAvatarRtcInfo Rtc{ get; set; }

        /// <summary>
        /// <p>渲染端进入RTC 房间时用的用户 ID</p><p>编辑好的视频就是用这个身份发布出来的。要看编辑结果，订阅这个用户的流就行。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenderUid")]
        public string RenderUid{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LiveId", this.LiveId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamObj(map, prefix + "Rtc.", this.Rtc);
            this.SetParamSimple(map, prefix + "RenderUid", this.RenderUid);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

