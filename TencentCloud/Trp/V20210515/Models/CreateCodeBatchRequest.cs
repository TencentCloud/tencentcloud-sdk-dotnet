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

namespace TencentCloud.Trp.V20210515.Models
{
    using System.Collections.Generic;

    public class CreateCodeBatchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpId")]
        public ulong? CorpId{ get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MerchantId")]
        public string MerchantId{ get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// 批次类型 0:溯源 1:营销
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchType")]
        public ulong? BatchType{ get; set; }

        /// <summary>
        /// 批次ID，留空时系统自动生成
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchId")]
        public string BatchId{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 模板ID，或者活动ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MpTpl")]
        public string MpTpl{ get; set; }

        /// <summary>
        /// 克隆批次ID，同时会复制溯源信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloneId")]
        public string CloneId{ get; set; }

        /// <summary>
        /// 批次编号，业务字段不判断唯一性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchCode")]
        public string BatchCode{ get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidDate")]
        public string ValidDate{ get; set; }

        /// <summary>
        /// 生产日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductionDate")]
        public string ProductionDate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CorpId", this.CorpId);
            this.SetParamSimple(map, prefix + "MerchantId", this.MerchantId);
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "BatchType", this.BatchType);
            this.SetParamSimple(map, prefix + "BatchId", this.BatchId);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "MpTpl", this.MpTpl);
            this.SetParamSimple(map, prefix + "CloneId", this.CloneId);
            this.SetParamSimple(map, prefix + "BatchCode", this.BatchCode);
            this.SetParamSimple(map, prefix + "ValidDate", this.ValidDate);
            this.SetParamSimple(map, prefix + "ProductionDate", this.ProductionDate);
        }
    }
}

