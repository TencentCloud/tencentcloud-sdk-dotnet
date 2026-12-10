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

namespace TencentCloud.Bm.V20180423.Models
{
    using System.Collections.Generic;

    public class ModifyPsaRegulationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 预授权规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PsaId")]
        public string PsaId{ get; set; }

        /// <summary>
        /// 预授权规则别名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PsaName")]
        public string PsaName{ get; set; }

        /// <summary>
        /// 维修中的实例上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepairLimit")]
        public ulong? RepairLimit{ get; set; }

        /// <summary>
        /// 预授权规则备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PsaDescription")]
        public string PsaDescription{ get; set; }

        /// <summary>
        /// 预授权规则关联故障类型ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTypeIds")]
        public ulong?[] TaskTypeIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PsaId", this.PsaId);
            this.SetParamSimple(map, prefix + "PsaName", this.PsaName);
            this.SetParamSimple(map, prefix + "RepairLimit", this.RepairLimit);
            this.SetParamSimple(map, prefix + "PsaDescription", this.PsaDescription);
            this.SetParamArraySimple(map, prefix + "TaskTypeIds.", this.TaskTypeIds);
        }
    }
}

