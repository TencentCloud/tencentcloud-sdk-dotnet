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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class IsolateLibraDBInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 只读分析引擎实例 ID 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIdList")]
        public string[] InstanceIdList{ get; set; }

        /// <summary>
        /// 是否是强制隔离
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceIsolate")]
        public bool? ForceIsolate{ get; set; }

        /// <summary>
        /// 隔离原因类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateReasonTypes")]
        public long?[] IsolateReasonTypes{ get; set; }

        /// <summary>
        /// 隔离原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateReason")]
        public string IsolateReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArraySimple(map, prefix + "InstanceIdList.", this.InstanceIdList);
            this.SetParamSimple(map, prefix + "ForceIsolate", this.ForceIsolate);
            this.SetParamArraySimple(map, prefix + "IsolateReasonTypes.", this.IsolateReasonTypes);
            this.SetParamSimple(map, prefix + "IsolateReason", this.IsolateReason);
        }
    }
}

