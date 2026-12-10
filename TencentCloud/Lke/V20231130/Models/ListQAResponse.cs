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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class ListQAResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>问答数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public string Total{ get; set; }

        /// <summary>
        /// <p>待校验问答数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaitVerifyTotal")]
        public string WaitVerifyTotal{ get; set; }

        /// <summary>
        /// <p>未采纳问答数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotAcceptedTotal")]
        public string NotAcceptedTotal{ get; set; }

        /// <summary>
        /// <p>已采纳问答数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptedTotal")]
        public string AcceptedTotal{ get; set; }

        /// <summary>
        /// <p>页码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>问答详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("List")]
        public ListQaItem[] List{ get; set; }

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
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "WaitVerifyTotal", this.WaitVerifyTotal);
            this.SetParamSimple(map, prefix + "NotAcceptedTotal", this.NotAcceptedTotal);
            this.SetParamSimple(map, prefix + "AcceptedTotal", this.AcceptedTotal);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamArrayObj(map, prefix + "List.", this.List);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

