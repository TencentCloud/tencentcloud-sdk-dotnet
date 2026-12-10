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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWQuotaDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>资源类型</p><p>枚举值：</p><ul><li>Consumer： 消费者</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>资源名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>配额类型</p><p>枚举值：</p><ul><li>RequestCount： 请求数</li><li>TotalToken： token总数</li><li>Cost： 成本</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>配额单位</p><p>枚举值：</p><ul><li>Day： 天</li><li>Week： 周</li><li>Month： 月</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodUnit")]
        public string PeriodUnit{ get; set; }

        /// <summary>
        /// <p>配额</p><p>如果是成本则数值单位是分，如 1000 表示 10.00 元</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public long? QuotaLimit{ get; set; }

        /// <summary>
        /// <p>启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Used")]
        public long? Used{ get; set; }

        /// <summary>
        /// <p>使用率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageRate")]
        public float? UsageRate{ get; set; }

        /// <summary>
        /// <p>预警级别</p><p>枚举值：</p><ul><li>Normal： 正常</li><li>Warning： 预警</li><li>NearLimit： 临近超限</li><li>Exceeded： 超限</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmLevel")]
        public string AlarmLevel{ get; set; }

        /// <summary>
        /// <p>配额规则来源</p><p>枚举值：</p><ul><li>Manual： 手动配置</li><li>Default： 默认配额</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>配额超限行为</p><p>枚举值：</p><ul><li>Reject： 拒绝请求</li><li>AllowOverage： 允许超支</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedAction")]
        public string ExceedAction{ get; set; }

        /// <summary>
        /// <p>创建时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>缓存是否计入限额</p><p>枚举值：</p><ul><li>Full： 全量计入</li><li>Exclude： 不计入网关缓存命中部分</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheHitStat")]
        public string CacheHitStat{ get; set; }

        /// <summary>
        /// <p>是否超限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetExceedPercentage")]
        public bool? SetExceedPercentage{ get; set; }

        /// <summary>
        /// <p>超限比例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedPercentage")]
        public ulong? ExceedPercentage{ get; set; }

        /// <summary>
        /// <p>精确使用量。Cost 单位为元，保留 1e-7 元精度；TotalToken 单位为 token；RequestCount 单位为次。旧版插件不提供精确值时省略，调用方可回退使用 Used；该值已换算为业务单位，不要再除以 ValueScale。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedExact")]
        public float? UsedExact{ get; set; }

        /// <summary>
        /// <p>消费者组完整层级路径。仅 ResourceType=ConsumerGroup 返回，未知时为空字符串；Consumer 行省略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupPath")]
        public string ConsumerGroupPath{ get; set; }

        /// <summary>
        /// <p>消费者组是否有效。仅 ResourceType=ConsumerGroup 返回；组不存在或非 active 时为 false。与配额规则 Enabled 区分，字段省略与 false 含义不同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupActive")]
        public bool? ConsumerGroupActive{ get; set; }

        /// <summary>
        /// <p>配额规则中，某资源对象的指定子资源配额信息。如资源对象“模型服务”的“指定模型服务”的配额信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResources")]
        public AIGWQuotaSubItem[] SubResources{ get; set; }

        /// <summary>
        /// <p>月度结转开关，默认 false。仅 PeriodUnit=Month 且 ResourceType=Consumer 且 SubResourceType=ModelService 且 Scope=All 时允许传 true。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryOverEnabled")]
        public bool? QuotaCarryOverEnabled{ get; set; }

        /// <summary>
        /// <p>月末结转额度上限，QuotaCarryOverEnabled=true 时必填，需 &gt;0 且 ≤ QuotaLimit；QuotaCarryOverEnabled=false 时忽略该字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryOverLimit")]
        public ulong? QuotaCarryOverLimit{ get; set; }

        /// <summary>
        /// <p>本期结转转入额度，未开启/本期无转入/维度不支持结转时为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryInAmount")]
        public ulong? QuotaCarryInAmount{ get; set; }

        /// <summary>
        /// <p>本期有效额度，= QuotaLimit + QuotaCarryInAmount（AllowOverage 场景叠加超支百分比）。未开启结转时 EffectiveLimit 退化为现状逻辑下的有效硬上限，不受影响</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveLimit")]
        public ulong? EffectiveLimit{ get; set; }

        /// <summary>
        /// <p>Consumer粒度某资源对象的配额范围，支持：全部模型服务（all）、指定模型服务（specified）</p><p>枚举值：</p><ul><li>All： 全部</li><li>Specified： 指定</li></ul><p>默认值：All</p><p>用户配额中，Scope 表示模型范围，UserScope 表示用户范围。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>Consumer粒度配额的资源类型，如“模型服务”</p><p>枚举值：</p><ul><li>ModelService： 模型服务</li></ul><p>默认值：ModelService</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceType")]
        public string SubResourceType{ get; set; }

        /// <summary>
        /// <p>Consumer粒度配额若支持指定子资源配额，则该项为子资源配额个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceCount")]
        public long? SubResourceCount{ get; set; }

        /// <summary>
        /// <p>用户配额的用量状态。Available 表示指定用户的用量可读，Unavailable 表示暂时无法读取，NotApplicable 表示每个用户模板没有单一用量。仅用户配额返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageStatus")]
        public string UsageStatus{ get; set; }

        /// <summary>
        /// <p>用户范围。Each 表示每个用户独立计量，Specified 表示指定用户。仅用户配额返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserScope")]
        public string UserScope{ get; set; }

        /// <summary>
        /// <p>规范化后的用户 ID，区分大小写。仅指定用户配额返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "PeriodUnit", this.PeriodUnit);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Used", this.Used);
            this.SetParamSimple(map, prefix + "UsageRate", this.UsageRate);
            this.SetParamSimple(map, prefix + "AlarmLevel", this.AlarmLevel);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "ExceedAction", this.ExceedAction);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "CacheHitStat", this.CacheHitStat);
            this.SetParamSimple(map, prefix + "SetExceedPercentage", this.SetExceedPercentage);
            this.SetParamSimple(map, prefix + "ExceedPercentage", this.ExceedPercentage);
            this.SetParamSimple(map, prefix + "UsedExact", this.UsedExact);
            this.SetParamSimple(map, prefix + "ConsumerGroupPath", this.ConsumerGroupPath);
            this.SetParamSimple(map, prefix + "ConsumerGroupActive", this.ConsumerGroupActive);
            this.SetParamArrayObj(map, prefix + "SubResources.", this.SubResources);
            this.SetParamSimple(map, prefix + "QuotaCarryOverEnabled", this.QuotaCarryOverEnabled);
            this.SetParamSimple(map, prefix + "QuotaCarryOverLimit", this.QuotaCarryOverLimit);
            this.SetParamSimple(map, prefix + "QuotaCarryInAmount", this.QuotaCarryInAmount);
            this.SetParamSimple(map, prefix + "EffectiveLimit", this.EffectiveLimit);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "SubResourceType", this.SubResourceType);
            this.SetParamSimple(map, prefix + "SubResourceCount", this.SubResourceCount);
            this.SetParamSimple(map, prefix + "UsageStatus", this.UsageStatus);
            this.SetParamSimple(map, prefix + "UserScope", this.UserScope);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
        }
    }
}

