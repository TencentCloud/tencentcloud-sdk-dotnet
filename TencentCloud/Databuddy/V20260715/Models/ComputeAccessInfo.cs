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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ComputeAccessInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 接入连接详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessConnectionDetail")]
        public string AccessConnectionDetail{ get; set; }

        /// <summary>
        /// 接入方式类型。枚举值：0（未指定）、1（引擎 JDBC 连接）、2（引擎 ODBC 连接）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public long? AccessType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessConnectionDetail", this.AccessConnectionDetail);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
        }
    }
}

