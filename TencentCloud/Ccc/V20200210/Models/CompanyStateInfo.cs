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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class CompanyStateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 申请单ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyName")]
        public string CompanyName{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTime")]
        public long? CheckTime{ get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckMsg")]
        public string CheckMsg{ get; set; }

        /// <summary>
        /// 审核状态，1-待审核，2-审核通过，3-驳回
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// 公司统一社会信用代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessId")]
        public string BusinessId{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public long? ModifyTime{ get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContractNo")]
        public string ContractNo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "CompanyName", this.CompanyName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "CheckTime", this.CheckTime);
            this.SetParamSimple(map, prefix + "CheckMsg", this.CheckMsg);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "BusinessId", this.BusinessId);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "ContractNo", this.ContractNo);
        }
    }
}

