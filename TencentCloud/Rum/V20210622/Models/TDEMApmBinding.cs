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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class TDEMApmBinding : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>序号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>apm实例所在的地域ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmRegionId")]
        public long? ApmRegionId{ get; set; }

        /// <summary>
        /// <p>apm实例所在的地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmRegion")]
        public string ApmRegion{ get; set; }

        /// <summary>
        /// <p>apm实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmInstanceId")]
        public string ApmInstanceId{ get; set; }

        /// <summary>
        /// <p>apm实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmInstanceName")]
        public string ApmInstanceName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "ApmRegionId", this.ApmRegionId);
            this.SetParamSimple(map, prefix + "ApmRegion", this.ApmRegion);
            this.SetParamSimple(map, prefix + "ApmInstanceId", this.ApmInstanceId);
            this.SetParamSimple(map, prefix + "ApmInstanceName", this.ApmInstanceName);
        }
    }
}

