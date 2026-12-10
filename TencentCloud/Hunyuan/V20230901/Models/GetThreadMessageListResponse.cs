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

namespace TencentCloud.Hunyuan.V20230901.Models
{
    using System.Collections.Generic;

    public class GetThreadMessageListResponse : TencentCloud.Common.AbstractSSEModel
    {
        
        /// <summary>
        /// 消息列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public ThreadMessage[] Data{ get; set; }

        /// <summary>
        /// 第一条消息 ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstID")]
        [System.Obsolete]
        public string FirstID{ get; set; }

        /// <summary>
        /// 已废弃
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastID")]
        [System.Obsolete]
        public long? LastID{ get; set; }

        /// <summary>
        /// 是否还有更多消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasMore")]
        public bool? HasMore{ get; set; }

        /// <summary>
        /// 对象类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Object")]
        public string Object{ get; set; }

        /// <summary>
        /// 第一条消息 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstMsgID")]
        public string FirstMsgID{ get; set; }

        /// <summary>
        /// 最后一条消息 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastMsgID")]
        public string LastMsgID{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。本接口为流式响应接口，当请求成功时，RequestId 会被放在 HTTP 响应的 Header "X-TC-RequestId" 中。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "FirstID", this.FirstID);
            this.SetParamSimple(map, prefix + "LastID", this.LastID);
            this.SetParamSimple(map, prefix + "HasMore", this.HasMore);
            this.SetParamSimple(map, prefix + "Object", this.Object);
            this.SetParamSimple(map, prefix + "FirstMsgID", this.FirstMsgID);
            this.SetParamSimple(map, prefix + "LastMsgID", this.LastMsgID);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

