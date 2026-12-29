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

    public class DescribeAvatarEditingSwitchResultResponse : TencentCloud.Common.AbstractModel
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
        /// <p>实时会话流的状态</p><p>枚举值：</p><ul><li>pending： 已受理</li><li>success： 成功</li><li>failed： 失败</li><li>timeout： 超时</li><li>not_found： 无该 SwitchId</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>业务失败码</p><p>为空，表示成功</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// <p>失败原因</p><p>成功时为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>该连接上发出的信令ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeqId")]
        public string SeqId{ get; set; }

        /// <summary>
        /// <p>该连接版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnId")]
        public string ConnId{ get; set; }

        /// <summary>
        /// <p>提交时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubmitTime")]
        public string SubmitTime{ get; set; }

        /// <summary>
        /// <p>任务完成的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishTime")]
        public string FinishTime{ get; set; }

        /// <summary>
        /// <p>生成的编辑 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchId")]
        public string SwitchId{ get; set; }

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
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "SeqId", this.SeqId);
            this.SetParamSimple(map, prefix + "ConnId", this.ConnId);
            this.SetParamSimple(map, prefix + "SubmitTime", this.SubmitTime);
            this.SetParamSimple(map, prefix + "FinishTime", this.FinishTime);
            this.SetParamSimple(map, prefix + "SwitchId", this.SwitchId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

