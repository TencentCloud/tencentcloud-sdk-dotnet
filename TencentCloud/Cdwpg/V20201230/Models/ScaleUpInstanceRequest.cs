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

namespace TencentCloud.Cdwpg.V20201230.Models
{
    using System.Collections.Generic;

    public class ScaleUpInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 变更资源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Case")]
        public string Case{ get; set; }

        /// <summary>
        /// 修改的参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifySpec")]
        public CNResourceSpec ModifySpec{ get; set; }

        /// <summary>
        /// 集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Case", this.Case);
            this.SetParamObj(map, prefix + "ModifySpec.", this.ModifySpec);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
        }
    }
}

