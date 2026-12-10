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

    public class PhysicalExamination : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 一般检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeneralExamination")]
        public GeneralExaminationBaseItem GeneralExamination{ get; set; }

        /// <summary>
        /// 内科
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternalMedicine")]
        public InternalMedicineBaseItem InternalMedicine{ get; set; }

        /// <summary>
        /// 外科
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Surgery")]
        public SurgeryBaseItem Surgery{ get; set; }

        /// <summary>
        /// 口腔科
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stomatology")]
        public StomatologyBaseItem Stomatology{ get; set; }

        /// <summary>
        /// 眼科
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ophthalmology")]
        public OphthalmologyBaseItem Ophthalmology{ get; set; }

        /// <summary>
        /// 耳鼻喉科
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Otolaryngology")]
        public OtolaryngologyBaseItem Otolaryngology{ get; set; }

        /// <summary>
        /// 妇科
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gynaecology")]
        public GynaecologyBaseItem Gynaecology{ get; set; }

        /// <summary>
        /// 未标准化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unclassified")]
        public KeyValueItem[] Unclassified{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "GeneralExamination.", this.GeneralExamination);
            this.SetParamObj(map, prefix + "InternalMedicine.", this.InternalMedicine);
            this.SetParamObj(map, prefix + "Surgery.", this.Surgery);
            this.SetParamObj(map, prefix + "Stomatology.", this.Stomatology);
            this.SetParamObj(map, prefix + "Ophthalmology.", this.Ophthalmology);
            this.SetParamObj(map, prefix + "Otolaryngology.", this.Otolaryngology);
            this.SetParamObj(map, prefix + "Gynaecology.", this.Gynaecology);
            this.SetParamArrayObj(map, prefix + "Unclassified.", this.Unclassified);
        }
    }
}

