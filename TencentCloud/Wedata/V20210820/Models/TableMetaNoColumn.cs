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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class TableMetaNoColumn : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>表的全局唯一ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableId")]
        public string TableId{ get; set; }

        /// <summary>
        /// <p>表名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// <p>责任人</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableOwnerName")]
        public string TableOwnerName{ get; set; }

        /// <summary>
        /// <p>数据源全局唯一ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public long? DatasourceId{ get; set; }

        /// <summary>
        /// <p>所属集群名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// <p>数据源名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceName")]
        public string DatasourceName{ get; set; }

        /// <summary>
        /// <p>数据库名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// <p>表路径</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePath")]
        public string TablePath{ get; set; }

        /// <summary>
        /// <p>表中文名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableNameCn")]
        public string TableNameCn{ get; set; }

        /// <summary>
        /// <p>元数据租户ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetastoreId")]
        public long? MetastoreId{ get; set; }

        /// <summary>
        /// <p>技术类型，可用值:HIVE,MYSQL,KAFKA, HBASE</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetastoreType")]
        public string MetastoreType{ get; set; }

        /// <summary>
        /// <p>表描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>列分隔符</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnSeparator")]
        public string ColumnSeparator{ get; set; }

        /// <summary>
        /// <p>存储格式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageFormat")]
        public string StorageFormat{ get; set; }

        /// <summary>
        /// <p>存储量，字节数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSize")]
        public long? StorageSize{ get; set; }

        /// <summary>
        /// <p>表类型，如hive MANAGED_TABLE;EXTERNAL_TABLE</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>最近数据变更时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>最近DDL变更时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdlModifyTime")]
        public string DdlModifyTime{ get; set; }

        /// <summary>
        /// <p>数据最后访问时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastAccessTime")]
        public string LastAccessTime{ get; set; }

        /// <summary>
        /// <p>所属项目英文名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectName")]
        public string ProjectName{ get; set; }

        /// <summary>
        /// <p>所属数据目录id（可能多个）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizCatalogIds")]
        public string[] BizCatalogIds{ get; set; }

        /// <summary>
        /// <p>所属数据目录（可能多个）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizCatalogNames")]
        public string[] BizCatalogNames{ get; set; }

        /// <summary>
        /// <p>true已收藏/false表示未收藏状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasFavorite")]
        public bool? HasFavorite{ get; set; }

        /// <summary>
        /// <p>存储量，已转为适合的单位展示</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSizeWithUnit")]
        public string StorageSizeWithUnit{ get; set; }

        /// <summary>
        /// <p>数据源引擎的实例ID：如EMR集群实例ID/数据源实例ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>数据来源技术类型：HIVE/MYSQL/HBASE/KAFKA等</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TechnologyType")]
        public string TechnologyType{ get; set; }

        /// <summary>
        /// <p>表英文名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableNameEn")]
        public string TableNameEn{ get; set; }

        /// <summary>
        /// <p>项目Id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>Kafka Topic 分区数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partitions")]
        public string Partitions{ get; set; }

        /// <summary>
        /// <p>Kafka Topic 副本数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicationFactor")]
        public string ReplicationFactor{ get; set; }

        /// <summary>
        /// <p>所属项目英中文名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectDisplayName")]
        public string ProjectDisplayName{ get; set; }

        /// <summary>
        /// <p>数据最后修改时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataModifyTime")]
        public string DataModifyTime{ get; set; }

        /// <summary>
        /// <p>集群ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>当前用户是否有管理员权限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasAdminAuthority")]
        public bool? HasAdminAuthority{ get; set; }

        /// <summary>
        /// <p>数据源展示名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceDisplayName")]
        public string DatasourceDisplayName{ get; set; }

        /// <summary>
        /// <p>数据库ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// <p>租户下对表的收藏总次数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FavoriteCount")]
        public long? FavoriteCount{ get; set; }

        /// <summary>
        /// <p>租户下对表的点赞总次数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LikeCount")]
        public long? LikeCount{ get; set; }

        /// <summary>
        /// <p>true已点赞/false表示未点赞状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasLike")]
        public bool? HasLike{ get; set; }

        /// <summary>
        /// <p>表的资产评分</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePropertyScore")]
        public TablePropertyScore TablePropertyScore{ get; set; }

        /// <summary>
        /// <p>表的热度值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableHeat")]
        public TableHeat TableHeat{ get; set; }

        /// <summary>
        /// <p>数据源ownerProjectId</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerProjectId")]
        public string OwnerProjectId{ get; set; }

        /// <summary>
        /// <p>表负责人ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableOwnerId")]
        public string TableOwnerId{ get; set; }

        /// <summary>
        /// <p>系统源-CLUSTER, DB-自定义源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceCategory")]
        public string DataSourceCategory{ get; set; }

        /// <summary>
        /// <p>表采集类型<br>TABLE, VIEW, MANAGED_TABLE(Hive管理表), EXTERNAL_TABLE(Hive外部表), VIRTUAL_VIEW(虚拟视图), MATERIALIZED_VIEW(物化视图), LATERAL_VIEW, INDEX_TABLE(索引表), END_SELECT(查询结构), INSTANCE(中间临时表类型(数据血缘)), CDW(CDW表类型)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaCrawlType")]
        public string MetaCrawlType{ get; set; }

        /// <summary>
        /// <p>是否视图</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsView")]
        public bool? IsView{ get; set; }

        /// <summary>
        /// <p>存储位置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// <p>生命周期</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeCycleTime")]
        public long? LifeCycleTime{ get; set; }

        /// <summary>
        /// <p>判断是否是分区表1 是 0否</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPartitionTable")]
        public long? IsPartitionTable{ get; set; }

        /// <summary>
        /// <p>分区字段 key</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionColumns")]
        public string[] PartitionColumns{ get; set; }

        /// <summary>
        /// <p>分区时间格式：yyyy-MM-dd</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateFormat")]
        public string DateFormat{ get; set; }

        /// <summary>
        /// <p>生命周期-分区保留天数【分区保留策略时有效】</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionExpireDays")]
        public long? PartitionExpireDays{ get; set; }

        /// <summary>
        /// <p>表附属信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableProperties")]
        public TableMetaProperty[] TableProperties{ get; set; }

        /// <summary>
        /// <p>环境，取值 prod或者 dev</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Environment")]
        public string Environment{ get; set; }

        /// <summary>
        /// <p>数据库模式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schema")]
        public string Schema{ get; set; }

        /// <summary>
        /// <p>关联数据眼信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectDatasourceList")]
        public GovDatasourceInfo[] CollectDatasourceList{ get; set; }

        /// <summary>
        /// <p>采集任务id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectJobId")]
        public string CollectJobId{ get; set; }

        /// <summary>
        /// <p>采集任务名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectJobName")]
        public string CollectJobName{ get; set; }

        /// <summary>
        /// <p>数据源urn</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Urn")]
        public string Urn{ get; set; }

        /// <summary>
        /// <p>是否有修改业务权限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasBizPermission")]
        public bool? HasBizPermission{ get; set; }

        /// <summary>
        /// <p>引擎侧创建人</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerByEngine")]
        public string OwnerByEngine{ get; set; }

        /// <summary>
        /// <p>用户无映射账户，请先完成账户映射后再来申请。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorTips")]
        public string ErrorTips{ get; set; }

        /// <summary>
        /// <p>是否支持select or ddl</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IfSupportCreateAndDDL")]
        public CreateAndDDLSupport IfSupportCreateAndDDL{ get; set; }

        /// <summary>
        /// <p>资产来源 历史默认值都是CRAWLER</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFromType")]
        public string DataFromType{ get; set; }

        /// <summary>
        /// <p>引擎侧责任人</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineOwner")]
        public string EngineOwner{ get; set; }

        /// <summary>
        /// <p>数据分层UUID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataLayerUuid")]
        public string DataLayerUuid{ get; set; }

        /// <summary>
        /// <p>数据分层名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataLayerName")]
        public string DataLayerName{ get; set; }

        /// <summary>
        /// <p>字段数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnCount")]
        public long? ColumnCount{ get; set; }

        /// <summary>
        /// <p>权限标记</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePermissionFlag")]
        public bool? TablePermissionFlag{ get; set; }

        /// <summary>
        /// <p>资产状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetStatus")]
        public long? AssetStatus{ get; set; }

        /// <summary>
        /// <p>资产等级</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetLevel")]
        public long? AssetLevel{ get; set; }

        /// <summary>
        /// <p>资产code</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCode")]
        public string AssetCode{ get; set; }

        /// <summary>
        /// <p>审批状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetAuditStatus")]
        public string AssetAuditStatus{ get; set; }

        /// <summary>
        /// <p>发布时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishedTime")]
        public string PublishedTime{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagInfoList")]
        public LabelTag[] TagInfoList{ get; set; }

        /// <summary>
        /// <p>标签值选择列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValueSelections")]
        public LabelValueSelection[] LabelValueSelections{ get; set; }

        /// <summary>
        /// <p>命名空间 - 对应TC-Catalog</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>Catalog来源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaFrom")]
        public string MetaFrom{ get; set; }

        /// <summary>
        /// <p>引擎侧创建者</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineCreator")]
        public string EngineCreator{ get; set; }

        /// <summary>
        /// <p>项目状态：0：禁用，1：启用，-3:禁用中，2：启用中</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectStatus")]
        public long? ProjectStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableId", this.TableId);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "TableOwnerName", this.TableOwnerName);
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "DatasourceName", this.DatasourceName);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "TablePath", this.TablePath);
            this.SetParamSimple(map, prefix + "TableNameCn", this.TableNameCn);
            this.SetParamSimple(map, prefix + "MetastoreId", this.MetastoreId);
            this.SetParamSimple(map, prefix + "MetastoreType", this.MetastoreType);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ColumnSeparator", this.ColumnSeparator);
            this.SetParamSimple(map, prefix + "StorageFormat", this.StorageFormat);
            this.SetParamSimple(map, prefix + "StorageSize", this.StorageSize);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "DdlModifyTime", this.DdlModifyTime);
            this.SetParamSimple(map, prefix + "LastAccessTime", this.LastAccessTime);
            this.SetParamSimple(map, prefix + "ProjectName", this.ProjectName);
            this.SetParamArraySimple(map, prefix + "BizCatalogIds.", this.BizCatalogIds);
            this.SetParamArraySimple(map, prefix + "BizCatalogNames.", this.BizCatalogNames);
            this.SetParamSimple(map, prefix + "HasFavorite", this.HasFavorite);
            this.SetParamSimple(map, prefix + "StorageSizeWithUnit", this.StorageSizeWithUnit);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "TechnologyType", this.TechnologyType);
            this.SetParamSimple(map, prefix + "TableNameEn", this.TableNameEn);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Partitions", this.Partitions);
            this.SetParamSimple(map, prefix + "ReplicationFactor", this.ReplicationFactor);
            this.SetParamSimple(map, prefix + "ProjectDisplayName", this.ProjectDisplayName);
            this.SetParamSimple(map, prefix + "DataModifyTime", this.DataModifyTime);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "HasAdminAuthority", this.HasAdminAuthority);
            this.SetParamSimple(map, prefix + "DatasourceDisplayName", this.DatasourceDisplayName);
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "FavoriteCount", this.FavoriteCount);
            this.SetParamSimple(map, prefix + "LikeCount", this.LikeCount);
            this.SetParamSimple(map, prefix + "HasLike", this.HasLike);
            this.SetParamObj(map, prefix + "TablePropertyScore.", this.TablePropertyScore);
            this.SetParamObj(map, prefix + "TableHeat.", this.TableHeat);
            this.SetParamSimple(map, prefix + "OwnerProjectId", this.OwnerProjectId);
            this.SetParamSimple(map, prefix + "TableOwnerId", this.TableOwnerId);
            this.SetParamSimple(map, prefix + "DataSourceCategory", this.DataSourceCategory);
            this.SetParamSimple(map, prefix + "MetaCrawlType", this.MetaCrawlType);
            this.SetParamSimple(map, prefix + "IsView", this.IsView);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamSimple(map, prefix + "LifeCycleTime", this.LifeCycleTime);
            this.SetParamSimple(map, prefix + "IsPartitionTable", this.IsPartitionTable);
            this.SetParamArraySimple(map, prefix + "PartitionColumns.", this.PartitionColumns);
            this.SetParamSimple(map, prefix + "DateFormat", this.DateFormat);
            this.SetParamSimple(map, prefix + "PartitionExpireDays", this.PartitionExpireDays);
            this.SetParamArrayObj(map, prefix + "TableProperties.", this.TableProperties);
            this.SetParamSimple(map, prefix + "Environment", this.Environment);
            this.SetParamSimple(map, prefix + "Schema", this.Schema);
            this.SetParamArrayObj(map, prefix + "CollectDatasourceList.", this.CollectDatasourceList);
            this.SetParamSimple(map, prefix + "CollectJobId", this.CollectJobId);
            this.SetParamSimple(map, prefix + "CollectJobName", this.CollectJobName);
            this.SetParamSimple(map, prefix + "Urn", this.Urn);
            this.SetParamSimple(map, prefix + "HasBizPermission", this.HasBizPermission);
            this.SetParamSimple(map, prefix + "OwnerByEngine", this.OwnerByEngine);
            this.SetParamSimple(map, prefix + "ErrorTips", this.ErrorTips);
            this.SetParamObj(map, prefix + "IfSupportCreateAndDDL.", this.IfSupportCreateAndDDL);
            this.SetParamSimple(map, prefix + "DataFromType", this.DataFromType);
            this.SetParamSimple(map, prefix + "EngineOwner", this.EngineOwner);
            this.SetParamSimple(map, prefix + "DataLayerUuid", this.DataLayerUuid);
            this.SetParamSimple(map, prefix + "DataLayerName", this.DataLayerName);
            this.SetParamSimple(map, prefix + "ColumnCount", this.ColumnCount);
            this.SetParamSimple(map, prefix + "TablePermissionFlag", this.TablePermissionFlag);
            this.SetParamSimple(map, prefix + "AssetStatus", this.AssetStatus);
            this.SetParamSimple(map, prefix + "AssetLevel", this.AssetLevel);
            this.SetParamSimple(map, prefix + "AssetCode", this.AssetCode);
            this.SetParamSimple(map, prefix + "AssetAuditStatus", this.AssetAuditStatus);
            this.SetParamSimple(map, prefix + "PublishedTime", this.PublishedTime);
            this.SetParamArrayObj(map, prefix + "TagInfoList.", this.TagInfoList);
            this.SetParamArrayObj(map, prefix + "LabelValueSelections.", this.LabelValueSelections);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "MetaFrom", this.MetaFrom);
            this.SetParamSimple(map, prefix + "EngineCreator", this.EngineCreator);
            this.SetParamSimple(map, prefix + "ProjectStatus", this.ProjectStatus);
        }
    }
}

