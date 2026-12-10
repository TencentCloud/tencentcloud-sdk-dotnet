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

    public class SwitchAvatarRealtimePromptResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通道ID，通常是待编辑的直播流的源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>实时编辑会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveId")]
        public string LiveId{ get; set; }

        /// <summary>
        /// <p>动作类型</p><p>枚举值：</p><ul><li>switch： 切换</li><li>remove： 删除</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpType")]
        public string OpType{ get; set; }

        /// <summary>
        /// <p>本次操作的个数</p><p>单位：个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageNum")]
        public ulong? ImageNum{ get; set; }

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
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "LiveId", this.LiveId);
            this.SetParamSimple(map, prefix + "OpType", this.OpType);
            this.SetParamSimple(map, prefix + "ImageNum", this.ImageNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

