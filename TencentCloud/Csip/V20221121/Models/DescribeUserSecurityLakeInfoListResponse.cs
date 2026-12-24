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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeUserSecurityLakeInfoListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账号安全湖列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("List")]
        public UserSecurityLakeInfo[] List{ get; set; }

        /// <summary>
        /// 已勾选账号日志接入量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedLogIngestion")]
        public long? SelectedLogIngestion{ get; set; }

        /// <summary>
        /// 已勾选账号日志存储量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedLogStorage")]
        public long? SelectedLogStorage{ get; set; }

        /// <summary>
        /// 安全湖数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "List.", this.List);
            this.SetParamSimple(map, prefix + "SelectedLogIngestion", this.SelectedLogIngestion);
            this.SetParamSimple(map, prefix + "SelectedLogStorage", this.SelectedLogStorage);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

