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

    public class ModifyCosAuditMonitorAccountRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 需要监测的appid信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorAppIdSet")]
        public ulong?[] MonitorAppIdSet{ get; set; }

        /// <summary>
        /// 选择存储桶映射关系
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindBucket")]
        public CosBucketId[] BindBucket{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamArraySimple(map, prefix + "MonitorAppIdSet.", this.MonitorAppIdSet);
            this.SetParamArrayObj(map, prefix + "BindBucket.", this.BindBucket);
        }
    }
}

