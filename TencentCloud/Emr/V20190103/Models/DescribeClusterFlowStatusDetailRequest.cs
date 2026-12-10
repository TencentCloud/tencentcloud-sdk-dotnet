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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeClusterFlowStatusDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// EMR实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 流程相关参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowParam")]
        public FlowParam FlowParam{ get; set; }

        /// <summary>
        /// 是否返回任务额外信息
        /// 默认: false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedExtraDetail")]
        public bool? NeedExtraDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamObj(map, prefix + "FlowParam.", this.FlowParam);
            this.SetParamSimple(map, prefix + "NeedExtraDetail", this.NeedExtraDetail);
        }
    }
}

