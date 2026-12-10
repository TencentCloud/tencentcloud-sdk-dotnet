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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class ModifyExclusiveInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 独享实例唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 独享实例name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 独享实例描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceDescription")]
        public string InstanceDescription{ get; set; }

        /// <summary>
        /// 独享实例参数配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public InstanceParameterInput[] Parameters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceDescription", this.InstanceDescription);
            this.SetParamArrayObj(map, prefix + "Parameters.", this.Parameters);
        }
    }
}

