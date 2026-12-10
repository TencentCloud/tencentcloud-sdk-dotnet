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

namespace TencentCloud.Npp.V20190823.Models
{
    using System.Collections.Generic;

    public class DeleteCallBackRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 业务appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizAppId")]
        public string BizAppId{ get; set; }

        /// <summary>
        /// 回拨请求响应中返回的 callId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallId")]
        public string CallId{ get; set; }

        /// <summary>
        /// 0：不管通话状态直接拆线（默认) 1：主叫响铃以后状态不拆线 2：主叫接听以后状态不拆线 3：被叫响铃以后状态不拆线 4：被叫接听以后状态不拆线
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CancelFlag")]
        public string CancelFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BizAppId", this.BizAppId);
            this.SetParamSimple(map, prefix + "CallId", this.CallId);
            this.SetParamSimple(map, prefix + "CancelFlag", this.CancelFlag);
        }
    }
}

