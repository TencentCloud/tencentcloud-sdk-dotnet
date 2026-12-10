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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ResourceUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>最近7天即将到期的额度</p><p>单位：无</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiringQuota")]
        public float? ExpiringQuota{ get; set; }

        /// <summary>
        /// <p>配额上限；未购买时为 0；IsUnlimited 为 true 时该值无意义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quota")]
        public float? Quota{ get; set; }

        /// <summary>
        /// <p>计量单位，同时决定 Quota/Used 的取值范围；枚举值：RESOURCE_UNIT_COUNT(1) 个、RESOURCE_UNIT_BYTE(2) 字节、RESOURCE_UNIT_PU(3) PU（仅此单位允许小数）、RESOURCE_UNIT_QPM(4) 次/分钟、RESOURCE_UNIT_TPM(5) token/分钟、RESOURCE_UNIT_CONCURRENCY(6) 并发路数、RESOURCE_UNIT_COMPUTE_UNIT(7) 计算单元</p><table><tbody><tr><td>枚举项</td><td>枚举值</td><td>描述</td></tr><tr><td>RESOURCE_UNIT_UNSPECIFIED</td><td>0</td><td>未指定</td></tr><tr><td>RESOURCE_UNIT_COUNT</td><td>1</td><td>个（成员、空间、应用、共享知识库数量等）</td></tr><tr><td>RESOURCE_UNIT_BYTE</td><td>2</td><td>字节（知识库容量、云盘容量）</td></tr><tr><td>RESOURCE_UNIT_PU</td><td>3</td><td>PU</td></tr><tr><td>RESOURCE_UNIT_QPM</td><td>4</td><td>次/分钟（应用接口 QPM）</td></tr><tr><td>RESOURCE_UNIT_TPM</td><td>5</td><td>token/分钟（专属 TPM）</td></tr><tr><td>RESOURCE_UNIT_CONCURRENCY</td><td>6</td><td>并发路数（专属并发）</td></tr><tr><td>RESOURCE_UNIT_COMPUTE_UNIT</td><td>7</td><td>计算单元（专属算力）</td></tr></tbody></table>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public long? Unit{ get; set; }

        /// <summary>
        /// <p>已用量；规格型资源（专属并发/专属 TPM/专属算力/应用接口 QPM）无用量概念，恒为 -1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Used")]
        public float? Used{ get; set; }

        /// <summary>
        /// <p>计费资源类型</p><p>枚举值：</p><ul><li>1： 套餐包</li><li>2： PU（资源包 PU / PU 扩容包）</li><li>3： 空间数量（工作空间扩容包）</li><li>4： 成员数量（坐席包，基础账号）</li><li>5： 知识库存储容量（知识库扩容包）</li><li>6： 共享知识库数量（知识库数量扩容包）</li><li>7： 应用数量（应用数量扩容包）</li><li>8：  云盘存储容量（云盘容量扩容包）</li><li>9： 应用接口 QPM（应用接口 QPM 并发扩容包）</li><li>10： 专属并发（规格型，无用量）</li><li>11：  专属 TPM（规格型，无用量）</li><li>12： 专属算力/计算单元（规格型，无用量）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public ulong? ResourceType{ get; set; }

        /// <summary>
        /// <p>赠送额度</p><p>单位：无</p><p>默认值：0</p><p>单位：无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendQuota")]
        public float? SendQuota{ get; set; }

        /// <summary>
        /// <p>套餐包额度</p><p>单位：无</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanQuota")]
        public float? PlanQuota{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExpiringQuota", this.ExpiringQuota);
            this.SetParamSimple(map, prefix + "Quota", this.Quota);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "Used", this.Used);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "SendQuota", this.SendQuota);
            this.SetParamSimple(map, prefix + "PlanQuota", this.PlanQuota);
        }
    }
}

