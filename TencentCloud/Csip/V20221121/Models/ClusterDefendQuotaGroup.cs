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

    public class ClusterDefendQuotaGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 本组账号 AppID 列表，为请求账号中属于本组的账号。最多与请求账号数相同，不重复，顺序与请求一致。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppIDList")]
        public long?[] AppIDList{ get; set; }

        /// <summary>
        /// 主机旗舰版授权额度池。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostLicense")]
        public ClusterDefendQuotaPool HostLicense{ get; set; }

        /// <summary>
        /// 容器防护核数额度池。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCore")]
        public ClusterDefendQuotaPool ContainerCore{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AppIDList.", this.AppIDList);
            this.SetParamObj(map, prefix + "HostLicense.", this.HostLicense);
            this.SetParamObj(map, prefix + "ContainerCore.", this.ContainerCore);
        }
    }
}

