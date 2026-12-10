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

namespace TencentCloud.Cbs.V20170312.Models
{
    using System.Collections.Generic;

    public class AutoSnapshotPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 已绑定当前定期快照策略的云盘ID列表。
        /// DescribeDiskAssociatedAutoSnapshotPolicy场景下该字段返回为空。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskIdSet")]
        public string[] DiskIdSet{ get; set; }

        /// <summary>
        /// 定期快照策略是否激活。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActivated")]
        public bool? IsActivated{ get; set; }

        /// <summary>
        /// 定期快照策略的状态。取值范围：
        /// <ul>
        ///   <li>NORMAL：正常</li>
        ///   <li>ISOLATED：已隔离</li>
        /// </ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSnapshotPolicyState")]
        public string AutoSnapshotPolicyState{ get; set; }

        /// <summary>
        /// 是否是跨账号复制快照, 1：是, 0: 不是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCopyToRemote")]
        public ulong? IsCopyToRemote{ get; set; }

        /// <summary>
        /// 使用该定期快照策略创建出来的快照是否永久保留。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPermanent")]
        public bool? IsPermanent{ get; set; }

        /// <summary>
        /// 定期快照下次触发的时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextTriggerTime")]
        public string NextTriggerTime{ get; set; }

        /// <summary>
        /// 定期快照策略名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSnapshotPolicyName")]
        public string AutoSnapshotPolicyName{ get; set; }

        /// <summary>
        /// 定期快照策略ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSnapshotPolicyId")]
        public string AutoSnapshotPolicyId{ get; set; }

        /// <summary>
        /// 定期快照的执行策略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public Policy[] Policy{ get; set; }

        /// <summary>
        /// 定期快照策略的创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 使用该定期快照策略创建出来的快照保留天数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public ulong? RetentionDays{ get; set; }

        /// <summary>
        /// 复制的目标账户ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyToAccountUin")]
        public string CopyToAccountUin{ get; set; }

        /// <summary>
        /// 已绑定当前定期快照策略的实例ID列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIdSet")]
        public string[] InstanceIdSet{ get; set; }

        /// <summary>
        /// 该定期快照创建的快照可以保留的月数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionMonths")]
        public ulong? RetentionMonths{ get; set; }

        /// <summary>
        /// 该定期快照创建的快照最大保留数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionAmount")]
        public ulong? RetentionAmount{ get; set; }

        /// <summary>
        /// 定期快照高级保留策略。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedRetentionPolicy")]
        public AdvancedRetentionPolicy AdvancedRetentionPolicy{ get; set; }

        /// <summary>
        /// 该复制快照策略的源端账户ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyFromAccountUin")]
        public string CopyFromAccountUin{ get; set; }

        /// <summary>
        /// 标签。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DiskIdSet.", this.DiskIdSet);
            this.SetParamSimple(map, prefix + "IsActivated", this.IsActivated);
            this.SetParamSimple(map, prefix + "AutoSnapshotPolicyState", this.AutoSnapshotPolicyState);
            this.SetParamSimple(map, prefix + "IsCopyToRemote", this.IsCopyToRemote);
            this.SetParamSimple(map, prefix + "IsPermanent", this.IsPermanent);
            this.SetParamSimple(map, prefix + "NextTriggerTime", this.NextTriggerTime);
            this.SetParamSimple(map, prefix + "AutoSnapshotPolicyName", this.AutoSnapshotPolicyName);
            this.SetParamSimple(map, prefix + "AutoSnapshotPolicyId", this.AutoSnapshotPolicyId);
            this.SetParamArrayObj(map, prefix + "Policy.", this.Policy);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
            this.SetParamSimple(map, prefix + "CopyToAccountUin", this.CopyToAccountUin);
            this.SetParamArraySimple(map, prefix + "InstanceIdSet.", this.InstanceIdSet);
            this.SetParamSimple(map, prefix + "RetentionMonths", this.RetentionMonths);
            this.SetParamSimple(map, prefix + "RetentionAmount", this.RetentionAmount);
            this.SetParamObj(map, prefix + "AdvancedRetentionPolicy.", this.AdvancedRetentionPolicy);
            this.SetParamSimple(map, prefix + "CopyFromAccountUin", this.CopyFromAccountUin);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

