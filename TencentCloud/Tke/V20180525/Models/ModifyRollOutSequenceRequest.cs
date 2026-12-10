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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ModifyRollOutSequenceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发布序列ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// 发布序列名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 发布序列步骤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SequenceFlows")]
        public SequenceFlow[] SequenceFlows{ get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "SequenceFlows.", this.SequenceFlows);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}

