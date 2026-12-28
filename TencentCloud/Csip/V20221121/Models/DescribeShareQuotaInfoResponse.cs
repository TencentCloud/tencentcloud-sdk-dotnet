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

    public class DescribeShareQuotaInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 统一共享计费模块的共享信息列表，按模块枚举值升序返回，共 8 个，不包含 COS 审计。COS 审计共享请通过 ModifyCosAuditMonitorAccount 接口维护。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("List")]
        public ShareQuotaModuleInfo[] List{ get; set; }

        /// <summary>
        /// 目标账号集合的账号信息列表，顺序与 MemberId 转换后的 AppID 列表排序去重后的顺序一致，最多为组织成员数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppInfoList")]
        public ShareQuotaAppInfo[] AppInfoList{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "AppInfoList.", this.AppInfoList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

