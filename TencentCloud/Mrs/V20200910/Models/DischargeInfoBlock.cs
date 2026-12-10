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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class DischargeInfoBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 疾病史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiseaseHistory")]
        public DiseaseHistoryBlock DiseaseHistory{ get; set; }

        /// <summary>
        /// 个人史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonalHistory")]
        public PersonalHistoryBlock PersonalHistory{ get; set; }

        /// <summary>
        /// 药物史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrugHistory")]
        public DrugHistoryBlock DrugHistory{ get; set; }

        /// <summary>
        /// 治疗相关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreatmentRecord")]
        public TreatmentRecordBlock TreatmentRecord{ get; set; }

        /// <summary>
        /// 文本段落
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParagraphBlock")]
        public ParagraphBlock ParagraphBlock{ get; set; }

        /// <summary>
        /// 数据在原PDF文件中的第几页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "DiseaseHistory.", this.DiseaseHistory);
            this.SetParamObj(map, prefix + "PersonalHistory.", this.PersonalHistory);
            this.SetParamObj(map, prefix + "DrugHistory.", this.DrugHistory);
            this.SetParamObj(map, prefix + "TreatmentRecord.", this.TreatmentRecord);
            this.SetParamObj(map, prefix + "ParagraphBlock.", this.ParagraphBlock);
            this.SetParamSimple(map, prefix + "Page", this.Page);
        }
    }
}

