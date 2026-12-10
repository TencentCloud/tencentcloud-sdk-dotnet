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

namespace TencentCloud.Eis.V20210601.Models
{
    using System.Collections.Generic;

    public class ListDeployableRuntimesMCRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// 实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public long? InstanceId{ get; set; }

        /// <summary>
        /// 版本类型 0-pro 1-lite
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanType")]
        public long? PlanType{ get; set; }

        /// <summary>
        /// 0：应用集成，1：API，2：ETL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuntimeClass")]
        public long? RuntimeClass{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "PlanType", this.PlanType);
            this.SetParamSimple(map, prefix + "RuntimeClass", this.RuntimeClass);
        }
    }
}

