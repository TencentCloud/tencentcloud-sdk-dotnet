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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class DescribeMsgRecordListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否有更多页</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasMore")]
        public bool? HasMore{ get; set; }

        /// <summary>
        /// <p>消息记录列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgRecordList")]
        public MsgRecord[] MsgRecordList{ get; set; }

        /// <summary>
        /// <p>下一页游标信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextCursor")]
        public string NextCursor{ get; set; }

        /// <summary>
        /// <p>上一页游标信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrevCursor")]
        public string PrevCursor{ get; set; }

        /// <summary>
        /// <p>符合条件的总记录数，用于前端分页显示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public string TotalCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "HasMore", this.HasMore);
            this.SetParamArrayObj(map, prefix + "MsgRecordList.", this.MsgRecordList);
            this.SetParamSimple(map, prefix + "NextCursor", this.NextCursor);
            this.SetParamSimple(map, prefix + "PrevCursor", this.PrevCursor);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

